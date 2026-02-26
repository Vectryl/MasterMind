using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MasterMindDesktopControl
{
    public class DarkModeBase
    {
        private static bool isDarkMode = true;

        /// <summary>
        /// Toggles the theme for a Window by replacing its theme ResourceDictionary.
        /// </summary>
        public static void ToggleMode(Window window)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme(window);

            // Apply theme to nested pages (NavigationWindow.Content)
            if (window.Content is Page currentPage)
                ApplyTheme((Page)window.Content, true);
        }

        /// <summary>
        /// Applies the current theme to the given Window by swapping the theme ResourceDictionary.
        /// </summary>
        public static void ApplyTheme(Window window)
        {
            if (window == null)
                return;

            // Determine the URI for the theme ResourceDictionary.
            Uri themeUri = isDarkMode
                ? new Uri("pack://application:,,,/Themes/DarkTheme.xaml")
                : new Uri("pack://application:,,,/Themes/LightTheme.xaml");

            // Remove any existing theme dictionaries.
            var dictionariesToRemove = new List<ResourceDictionary>();
            foreach (var dict in window.Resources.MergedDictionaries)
            {
                if (dict.Contains("IsThemeDictionary"))
                    dictionariesToRemove.Add(dict);
            }
            foreach (var dict in dictionariesToRemove)
            {
                window.Resources.MergedDictionaries.Remove(dict);
            }

            // Load and add the new theme dictionary.
            var newThemeDictionary = new ResourceDictionary { Source = themeUri };
            // Mark the dictionary so it can be found later.
            newThemeDictionary["IsThemeDictionary"] = true;
            window.Resources.MergedDictionaries.Add(newThemeDictionary);
        }

        /// <summary>
        /// Toggles the theme for a FrameworkElement (e.g. a Page) by replacing its theme ResourceDictionary.
        /// </summary>
        public static void ToggleMode(FrameworkElement element)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme(element);
        }

        /// <summary>
        /// Applies the current theme to the given FrameworkElement by swapping the theme ResourceDictionary.
        /// </summary>
        public static void ApplyTheme(FrameworkElement element, bool isSecondCall = false)
        {
            if (element == null)
                return;

            Uri themeUri = isDarkMode
                ? new Uri("Themes/DarkTheme.xaml", UriKind.Relative)
                : new Uri("Themes/LightTheme.xaml", UriKind.Relative);

            var dictionariesToRemove = new List<ResourceDictionary>();
            foreach (var dict in element.Resources.MergedDictionaries)
            {
                if (dict.Contains("IsThemeDictionary"))
                    dictionariesToRemove.Add(dict);
            }
            foreach (var dict in dictionariesToRemove)
            {
                element.Resources.MergedDictionaries.Remove(dict);
            }

            var newThemeDictionary = new ResourceDictionary { Source = themeUri };
            newThemeDictionary["IsThemeDictionary"] = true;
            element.Resources.MergedDictionaries.Add(newThemeDictionary);

            if (!isSecondCall)
            {
                NavigationWindow navWindow = Window.GetWindow(element) as NavigationWindow;
                ApplyTheme(navWindow);
            }
        }
    }
}
