using MasterMindWebBrowserService;
using MasterMindWebBrowserService.ApiClients;
using Model;
using System.Net.WebSockets;
using System.Text;

public class WebSocketService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<WebSocketService> _logger;

    public WebSocketService(IHttpContextAccessor httpContextAccessor, ILogger<WebSocketService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task HandleWebSocketQueueAsync(WebSocket webSocket)
    {
        try
        {
            string sessionToken = _httpContextAccessor.HttpContext.Request.Cookies["SessionToken"];

            if (string.IsNullOrEmpty(sessionToken))
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "No session token", CancellationToken.None);
                return;
            }
            User player = await AccountServiceClient.Instance.GetUserAsync(sessionToken);
            if (player == null)
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Player not found", CancellationToken.None);
                return;
            }

            while (webSocket.State == WebSocketState.Open && (await AccountServiceClient.Instance.GetUserAsync(sessionToken)).IsInQueue)
            {
                var isMatchfound = await GameApiClient.Instance.GetGameAsync(player.SessionToken) != null;

                var statusMessage = isMatchfound ? "1" : "0";
                byte[] response = Encoding.UTF8.GetBytes(statusMessage);

                await webSocket.SendAsync(new ArraySegment<byte>(response), WebSocketMessageType.Text, true, CancellationToken.None);
                if (isMatchfound)
                    return; 
                await Task.Delay(50); 
            }
        }
        catch { }
        finally
        {
            await OnDisconnect(webSocket);
        }
    }


    public async Task HandleWebSocketOngoingAsync(WebSocket webSocket)
    {
        try
        {
            if (_httpContextAccessor.HttpContext == null)
            {
                _logger.LogWarning("No HttpContext available, closing connection.");
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "No HttpContext", CancellationToken.None);
                return;
            }

            string sessionToken = _httpContextAccessor.HttpContext.Request.Cookies["SessionToken"];
            if (string.IsNullOrEmpty(sessionToken))
            {
                _logger.LogWarning("No session token found, closing connection.");
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "No session token", CancellationToken.None);
                return;
            }

            User player = await AccountServiceClient.Instance.GetUserAsync(sessionToken);
            if (player == null)
            {
                _logger.LogWarning("Player not found, closing connection.");
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Player not found", CancellationToken.None);
                return;
            }

            GameLog game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
            if (game == null)
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Game not found", CancellationToken.None);
                return;
            }

            while (webSocket.State == WebSocketState.Open)
            {
                game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
                if (game == null)
                    break;

                bool isGameOver = game.IsFinished;
                string statusMessage = isGameOver ? "2" : GetOpponentTurnStatus(game, player);
                
                statusMessage = $"{statusMessage},{game.GetRemainingMilliseconds()}";

                var message = Encoding.UTF8.GetBytes(statusMessage);
                await webSocket.SendAsync(new ArraySegment<byte>(message), WebSocketMessageType.Text, true, CancellationToken.None);

                await Task.Delay(50);  
            }
        }
        catch (WebSocketException wsEx)
        {
            _logger.LogInformation("WebSocket closed unexpectedly: {Message}", wsEx.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in WebSocket handler.");
        }
        finally
        {
            if (webSocket.State != WebSocketState.Closed &&
                webSocket.State != WebSocketState.Aborted)
            {
                try
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed", CancellationToken.None);
                }
                catch (Exception closeEx)
                {
                    // Suppress known WebSocket closure error.
                    if (!closeEx.Message.Contains("The remote party closed the WebSocket connection without completing the close handshake"))
                    {
                        // Optionally log unexpected exceptions at a low level:
                        _logger.LogDebug("Unexpected error during WebSocket close: {Message}", closeEx.Message);
                    }
                    // Otherwise, do nothing.
                }
            }
        }
    }

    private string GetOpponentTurnStatus(GameLog game, Player player)
    {
        GameTurn oppTurn = game.GetOpponentTurn(player);
        if (oppTurn == null)
            return "000";
        return oppTurn.Score + oppTurn.ID;
    }

    private async Task OnDisconnect(WebSocket webSocket)
    {
        try
        {
            string sessionToken = _httpContextAccessor.HttpContext?.Request.Cookies["SessionToken"];
            if (!string.IsNullOrEmpty(sessionToken))
            {
                User player = await AccountServiceClient.Instance.GetUserAsync(sessionToken);
                if (player != null)
                {
                    await MatchmakingApiClient.Instance.RemovePlayerAsync(player);
                }
            }

            if (webSocket.State != WebSocketState.Closed &&
                webSocket.State != WebSocketState.Aborted)
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed", CancellationToken.None);
            }
        }
        catch { }
    }


}
