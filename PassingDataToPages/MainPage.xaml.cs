namespace PassingDataToPages
{
    public partial class MainPage : ContentPage
    {
        int selectedIndex = -1;
        public MainPage()
        {
            InitializeComponent();
            ListView listView = new ListView();
            listView.ItemsSource = GlobalData.employeeList;
            listView.ItemTemplate = new DataTemplate(typeof(TextCell));
            listView.ItemTemplate.SetBinding(TextCell.TextProperty, "LName");
            listView.ItemTemplate.SetBinding(TextCell.DetailProperty, "FName");
            listView.ItemSelected += (sender, args) =>
            {
                selectedIndex = args.SelectedItemIndex;
            };
            Button empDetails = new Button
            {
                Text = "employee details",
                HorizontalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.WordWrap
            };
            empDetails.Clicked += async (sender, args) =>
            {
                if (selectedIndex != -1)
                {
                    await Navigation.PushAsync(new EmployeeDetails(selectedIndex));
                }
                else
                {
                    await DisplayAlert("Warning", "Select an Item Retard", "OK");
                }
            };
            VerticalStackLayout stack = new VerticalStackLayout
            {
                Padding = 15,
                Children =
                {
                    listView,
                    empDetails
                }
            };
            this.Content = stack;
        }
        
    }

}
