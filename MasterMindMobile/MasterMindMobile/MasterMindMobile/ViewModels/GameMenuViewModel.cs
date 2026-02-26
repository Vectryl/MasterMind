using MasterMindWebBrowserService.ApiClients;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MasterMindMobile.ViewModels
{
    class GameMenuViewModel : INotifyPropertyChanged
    {
        private bool _isMatchmakingActive;
        public bool IsMatchmakingActive
        {
            get => _isMatchmakingActive;
            set => SetProperty(ref _isMatchmakingActive, value);
        }

        private string _playerName;
        public string PlayerName
        {
            get => _playerName;
            set => SetProperty(ref _playerName, value);
        }

        private int _selectedTimeControl = 150;
        public int SelectedTimeControl
        {
            get => _selectedTimeControl;
            set => SetProperty(ref _selectedTimeControl, value);
        }

        private int _selectedBot = 1;
        public int SelectedBot
        {
            get => _selectedBot;
            set => SetProperty(ref _selectedBot, value);
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
    }
}
