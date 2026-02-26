using System.Text.RegularExpressions;
using Xamarin.Forms;

namespace MasterMindMobile.Behaviors
{
    public class EmailValidationBehavior : Behavior<Entry>
    {
        const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$"; // Basic email pattern

        // Set bindable properties
        public static readonly BindableProperty IsValidProperty =
            BindableProperty.Create(nameof(IsValid), typeof(bool), typeof(EmailValidationBehavior), false);

        public bool IsValid
        {
            get => (bool)GetValue(IsValidProperty);
            set => SetValue(IsValidProperty, value);
        }

        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += OnEntryTextChanged;
            base.OnAttachedTo(entry);
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnEntryTextChanged;
            base.OnDetachingFrom(entry);
        }

        private void OnEntryTextChanged(object sender, TextChangedEventArgs args)
        {
            var entry = (Entry)sender;
            IsValid = Regex.IsMatch(args.NewTextValue, emailRegex, RegexOptions.IgnoreCase);

            entry.TextColor = IsValid ?
                (Color)Application.Current.Resources["TextWhite"] :
                Color.Red;
        }
    }
}