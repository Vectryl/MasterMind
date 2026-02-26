namespace MasterMindWebBrowserService
{
    public class MatchmakingData
    {
        public static MatchmakingData Instance { get; private set; }

        public MatchmakingData()
        {
            Instance = this;
        }

        public bool IsActive { get; set; }
        public List<int> ActiveTimeControls { get; set; }
        public List<string> ActiveTimeControlsCategories { get; set; }
    }
}
