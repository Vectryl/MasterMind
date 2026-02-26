using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    public partial class ErrorPage : ContentPage
    {
        public ErrorPage(string errorMessage, bool isRetry)
        {
            InitializeComponent();
            ErrorMessageLabel.Text = errorMessage;
            RetryButton.IsVisible = isRetry;
        }
    }
}