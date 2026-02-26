using MasterMindWebBrowserService;
using MasterMindWebBrowserService.ApiClients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;
using Model;
using System.Numerics;

namespace MasterMindWebBrowserService.Pages
{
    public class GameModel : PageModel
    {
        [BindProperty]
        public string CurrentTurnFirst { get; set; }

        [BindProperty]
        public string CurrentTurnSecond { get; set; }

        [BindProperty]
        public string CurrentTurnThird { get; set; }

        [BindProperty]
        public string CurrentTurnFourth { get; set; }

        private GameLog Game { get; set; }
        private Player player { get; set; }

        public GameModel()
        {
            CurrentTurnFirst = string.Empty;
            CurrentTurnSecond = string.Empty;
            CurrentTurnThird = string.Empty;
            CurrentTurnFourth = string.Empty;
        }

        public async Task<IActionResult> OnGet()
        {
            User player = await GetPlayerData();
            if (player == null)
                return RedirectToPage("Login");

            Game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);

            if (Game != null && Game.IsExpired())
            {
                await GameApiClient.Instance.FinishGameAsync(player.SessionToken);

                IActionResult result = SetPage(player, Game);

                await GameApiClient.Instance.EndAsync(player.SessionToken);

                return result;
            }
            return SetPage(player, Game);
        }

        public async Task<IActionResult> OnPostPlayMoveBot()
        {
            User player = await GetPlayerData();
            if (player == null)
                return RedirectToPage("Index");

            Game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);

            if (Game == null)
                return RedirectToPage("Index");

            GameTurn turn = CreateGameTurn(player.ID);

            if ((await GameApiClient.Instance.UpdatePlayerAsync(player.SessionToken, turn)) == "40")
                await AccountServiceClient.Instance.SetIsInQueueAsync(false, player.SessionToken);

            return RedirectToPage("Game");
        }
        public async Task<IActionResult> OnPostPlayWithBot(int bot)
        {
            User player = await GetPlayerData();
            if (player == null)
                return RedirectToPage("Index");

            if (!(player.IsInQueue || player.IsPlaying))
            {
                await InitializeBotGame(player, bot);
            }

            return await SetPage(player);
        }
        private async Task InitializeBotGame(User player, int bot)
        {
            if (bot < 1 || Constants.bots.Length < bot)
                bot = 1;
            BotModel botModel = Constants.bots[bot - 1];
            GameLog game = new GameLog(150, player, botModel, 0);

            await GameApiClient.Instance.AddGameAsync(game);
            Game = game;
            player.IsPlaying = true;
            await AccountServiceClient.Instance.SetIsPlayingAsync(player.IsPlaying, player.SessionToken);
            Game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
        }

        public async Task<IActionResult> OnPostForfeit()
        {
            string sessionToken = GetSessionToken();

            if (sessionToken == null)
                return RedirectToPage("Index");
            
            await GameApiClient.Instance.ForfeitAsync(sessionToken);

            User player = await GetPlayerData();

            GameLog game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
            await GameApiClient.Instance.EndAsync(player.SessionToken);

            return SetPage(player, game);
        }
        public async Task<IActionResult> OnPostPlayMove()
        {
            User player = await GetPlayerData();

            if (player == null)
                return RedirectToPage("Index");

            GameTurn turn = CreateGameTurn(player.ID);

            if (await GameApiClient.Instance.UpdatePlayerAsync(player.SessionToken, turn) == "40")
            {
                Game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
                await GameApiClient.Instance.EndAsync(player.SessionToken);
                return SetPage(player, Game);
            }

            return await SetPage(player);
        }
        public async Task<IActionResult> OnPostQueueMatch(int timeControl = 150)
        {
            User player = await GetPlayerData();
            if (player == null)
                return RedirectToPage("Index");

            if (player.IsInQueue || player.IsPlaying)
                return await SetPage(player);

            player.TimeControl = timeControl;

            if (await MatchmakingApiClient.Instance.AddPlayerAsync(player))
            {
                player.IsInQueue = true;
                await AccountServiceClient.Instance.SetIsInQueueAsync(player.IsInQueue, player.SessionToken);
            }

            return await SetPage(player);
        }
        public async Task<IActionResult> OnPostTryDequeue()
        {
            User player = await GetPlayerData();

            if (player == null)
                return RedirectToPage("Index");

            if (await MatchmakingApiClient.Instance.RemovePlayerAsync(player))
            {
                player.IsInQueue = false;
                await AccountServiceClient.Instance.SetIsInQueueAsync(player.IsInQueue, player.SessionToken);
            }

            return await SetPage(player);
        }

        private async Task<IActionResult> SetPage(User player)
        {
            GameLog game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
            return SetPage(player, game);
        }
        private IActionResult SetPage(User player, GameLog game)
        {
            SetTheme();

            if (player.IsPlaying == (game == null))
            {
                player.IsPlaying = game != null;
                player.IsInQueue = player.IsPlaying ? false : player.IsInQueue;
                AccountServiceClient.Instance.SetIsPlayingAsync(player.IsPlaying, GetSessionToken()).Wait();
            }

            ViewData["Game"] = game;
            ViewData["Player"] = player;
            return Page();
        }
        private void SetTheme()
        {
            string theme = HttpContext.Items["theme"] as string ?? "dark";
            ViewData["Theme"] = theme;
        }

        private GameTurn CreateGameTurn(int playerId)
        {
            return new GameTurn(new int[] { ColorToInt(CurrentTurnFirst), ColorToInt(CurrentTurnSecond), ColorToInt(CurrentTurnThird), ColorToInt(CurrentTurnFourth) }, 0, 0, string.Empty, 0, playerId);
        }

        public static int ColorToInt(string color)
        {
            var colorMap = new Dictionary<string, int>
                 {
                    { "red", 1 },
                    { "yellow", 2 },
                    { "green", 3 },
                    { "orange", 4 },
                    { "pink", 5 },
                    { "purple", 6 },
                    { "blue", 7 },
                    { "white", 8 }
                };

            if (colorMap.ContainsKey(color.ToLower())) // Convert color to lowercase to handle case insensitivity
            {
                return colorMap[color.ToLower()];
            }
            // Default case if color is not in the map
            throw new ArgumentException("Invalid color", nameof(color));
        }
        public static string IntToColor(int num)
        {
            var colorMap = new Dictionary<int, string>
                 {
                    { 1,"red" },
                    {  2 ,"yellow"},
                    {  3 , "green"},
                    {  4 , "orange"},
                    {  5 , "pink"},
                    {  6, "purple" },
                    {  7 ,"blue"},
                    { 8,  "white" }
                };

            if (colorMap.ContainsKey(num))
            {
                return colorMap[num];
            }
            // Default case if color is not in the map
            throw new ArgumentException("Invalid color", num.ToString());
        }

        public async Task<User> GetPlayerData()
        {
            string sessionToken;
            Request.Cookies.TryGetValue("SessionToken", out sessionToken);

            return await AccountServiceClient.Instance.GetUserAsync(sessionToken);
        }
        public string GetSessionToken()
        {
            string sessionToken;
            Request.Cookies.TryGetValue("SessionToken", out sessionToken);
            return sessionToken;
        }
    }
}
