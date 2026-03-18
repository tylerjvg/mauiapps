namespace TwoWayBinding
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            //InitializeComponent();
            ItemBindable itemBindable = new ItemBindable();
            itemBindable.Title = "First";
            itemBindable.Description = "1st Item";
            this.BindingContext = itemBindable;

            Entry titleEntry = new Entry()
            {
                HorizontalOptions = LayoutOptions.Center,

            };
            titleEntry.SetBinding(Entry.TextProperty, new Binding("Title"));

            Button objectDisplay = new Button
            {
                Text = "Display oject content",
                HorizontalOptions = LayoutOptions.Center
            };
            objectDisplay.Clicked += async (sender, e) =>
            {
                await DisplayAlert("Item Object Data", "title: " + itemBindable.Title.ToString(), "OK");
            };

            Button updateObj = new Button
            {
                Text = "Update",
                HorizontalOptions = LayoutOptions.Center
            };
            updateObj.Clicked += async (sender, args) =>
            {
                itemBindable.Title = "Updated Data";
            };

            this.Content = new VerticalStackLayout
            {
                Children =
                {
                    titleEntry,
                    objectDisplay,
                    updateObj

                }
            };
        }

        private void ObjectDisplay_Clicked(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
