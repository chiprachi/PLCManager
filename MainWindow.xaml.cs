using System.Windows;
using System.Windows.Controls;
using PlcManager.Views;

namespace PlcManager;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        LoadHome(); // default page
    }

    // 🏠 Default (Tabs Page)
    private void LoadHome()
    {
        var tab = new TabControl();

        tab.Items.Add(new TabItem
        {
            Header = "Config",
            Content = new PlcConfigPage()
        });

        tab.Items.Add(new TabItem
        {
            Header = "Mapping",
            Content = new MappingPage()
        });

        MainContent.Content = tab;

        // 🔥 Hide Home button
        HomeButton.Visibility = Visibility.Collapsed;
    }

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        LoadHome();
    }

    private void OpenPlc_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new PlcConnectionsPage();

        // 🔥 Show Home button
        HomeButton.Visibility = Visibility.Visible;
    }

    private void OpenTags_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new TagsPage();

        // 🔥 Show Home button
        HomeButton.Visibility = Visibility.Visible;
    }
}