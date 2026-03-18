using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiNavigation
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            Label ButtonLabel = new Label
            {
                Text = "Click button below to navigate to page 2",
                HorizontalOptions = LayoutOptions.Center
            };

            // navigate to another apge using a button event
            Button page2Button = new Button
            {
                Text = "go to page 2",
            };

            page2Button.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(new Page2());
            };

            //popup an action sheet using a button
            Button ActionSheetButton = new Button
            {
                Text = "Show the action sheet menu"
            };

            ActionSheetButton.Clicked += async (sender, args) =>
            {
                string action = await DisplayActionSheet("Options", "Cancel", null, "Page 2", "Page 3");
                if (action == "Page2")
                {
                    await Navigation.PushAsync(new Page2());
                }
                else if (action == "Page3")
                {
                    await Navigation.PushAsync(new Page3());
                }
                
            };

            //Navigate using toolbar items
            ToolbarItems.Clear();
            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Page 2",
                Order = ToolbarItemOrder.Secondary,
                Priority = 1,
                Command = new Command(() => Navigation.PushAsync(new Page2()))
            });

            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Page 3",
                Order = ToolbarItemOrder.Secondary,
                Priority = 2,
                Command = new Command(() => Navigation.PushAsync(new Page3()))
            });

            //navigate using listview

            ListView listView = new ListView();
            listView.ItemsSource = new ListItem[]
            {
                new ListItem {Title = "Page2", Description = "Second page"},
                new ListItem {Title = "Page3", Description = "THird page"}
            };
            listView.ItemTemplate = new DataTemplate(typeof(TextCell));
            listView.ItemTemplate.SetBinding(TextCell.TextProperty, new Binding("Text"));
            listView.ItemTapped += async (sender, args) =>
            {
                ListItem item = (ListItem)args.Item;
                if (item == null)
                {
                    return;
                }
                if (item.Title == "Page2")
                {
                    await Navigation.PushAsync(new Page2());
                }
                else if (item.Title == "Page3")
                {
                    await Navigation.PushAsync(new Page3());
                }
            };

            VerticalStackLayout vstack = new VerticalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    ButtonLabel,
                    page2Button,
                    ActionSheetButton
                }
            };

            this.Content = vstack;
        }

    }

}
