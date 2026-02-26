using MasterMindMobile.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace MasterMindMobile
{
    public class NavigationService
    {
        private ContentView _mainContentContainer;

        public void Initialize(ContentView contentContainer)
        {
            _mainContentContainer = contentContainer;
        }

        public void NavigateTo(ContentPage page) // Changed from Page to ContentPage
        {
            _mainContentContainer.Content = page.Content;

            // If you need to preserve the BindingContext
            if (page.BindingContext != null)
            {
                _mainContentContainer.BindingContext = page.BindingContext;
            }
        }
    }
}
