namespace TabbedPageEx
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            Button button = new Button
            {
                Text = "Go to tabbed page"
            };
            button.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(new TabbedPage1());
            };
            VerticalStackLayout stack = new VerticalStackLayout
            {
                Children =
                {
                    button
                }
            };
            this.Title = "Home";
            this.Padding = 15;
            this.Content = stack;
        }

    }

}
