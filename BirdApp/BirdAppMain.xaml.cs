namespace BirdAppMaui;

public partial class BirdAppMain : ContentPage
{
    Label BirdNameLabel = new Label
    {
        HorizontalOptions = LayoutOptions.Center
    };

    Label BirdLocationLabel = new Label
    {
        HorizontalOptions = LayoutOptions.Center
    };

    Label DetailsLabel = new Label
    {
        HorizontalOptions = LayoutOptions.Center
    };

    Image BirdImage = new Image
    {
        HeightRequest = 200,
        WidthRequest= 200,
        HorizontalOptions = LayoutOptions.Center
    };
    
    public BirdAppMain()
    {
        //InitializeComponent();
        BuildBirdData bd = new BuildBirdData();
        Picker picker = new Picker
        {
            Title = "Bird App",
            TitleColor = Colors.Aquamarine,
        };
        picker.ItemsSource = bd.Birds;
        picker.ItemDisplayBinding = new Binding("Name");
        picker.SelectedIndexChanged += OnPickerSelectedIndexChanged;
        picker.HorizontalOptions = LayoutOptions.Center;

        Label PickerTitle = new Label
        {
            Text = "Select bird from list: ",
            //HorizontalOptions = LayoutOptions.Center,
            FontAttributes = FontAttributes.Bold
        };
        Label BirdCommonNameTitle = new Label
        {
            Text = "Bird common name: ",
            FontAttributes= FontAttributes.Bold,
            //HorizontalOptions = LayoutOptions.Center
        };
        Label BirdLocationTitle = new Label
        {
            Text = "Bird indigenous location: ",
            //HorizontalOptions = LayoutOptions.Center,
            FontAttributes = FontAttributes.Bold
        };
        Label BirdDetailsTitle = new Label
        {
            Text = "Bird description: ",
            //HorizontalOptions = LayoutOptions.Center,
            FontAttributes = FontAttributes.Bold
        };
        Label BirdImageTitle = new Label
        {
            Text = "Bird Picture: ",
            //HorizontalOptions = LayoutOptions.Center,
            FontAttributes = FontAttributes.Bold
        };

        HorizontalStackLayout hStackName = new HorizontalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                BirdCommonNameTitle,
                BirdNameLabel
            }
        };
        HorizontalStackLayout hStackLocation = new HorizontalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                BirdLocationTitle,
                BirdLocationLabel
            }
        };
        HorizontalStackLayout hStackDetails = new HorizontalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                BirdLocationTitle,
                BirdLocationLabel
            }
        };
        HorizontalStackLayout hStackImage = new HorizontalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                BirdImageTitle,
                BirdImage
            }
        };
        HorizontalStackLayout hStackPicker = new HorizontalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                PickerTitle,
                picker
            }
        };

        Grid birdGrid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition{Height = GridLength.Auto},
                new RowDefinition{Height = GridLength.Auto},
                new RowDefinition{Height = GridLength.Auto},
                new RowDefinition{Height = GridLength.Auto},
                new RowDefinition{Height = GridLength.Auto},
            },
            ColumnDefinitions =
            {
                new ColumnDefinition{Width = GridLength.Auto},
                new ColumnDefinition{Width = GridLength.Auto}
            }
        };

        birdGrid.Add(PickerTitle, 0, 0); //col0 row0
        birdGrid.Add(picker, 1, 0); //col1 row0
        birdGrid.Add(BirdCommonNameTitle, 0, 1);
        birdGrid.Add(BirdNameLabel, 1, 1);
        birdGrid.Add(BirdLocationTitle, 0, 2);
        birdGrid.Add(BirdLocationLabel, 1, 2);
        birdGrid.Add(BirdImageTitle, 0, 3);
        birdGrid.Add(BirdImage, 1, 3);
        birdGrid.Add(BirdDetailsTitle, 0, 4);
        birdGrid.Add(DetailsLabel, 1, 4);


        VerticalStackLayout vStack = new VerticalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Margin = new Thickness(15, 25, 15, 20),
            Children =
            {
                birdGrid
                //picker,
                //BirdNameLabel,
                //BirdLocationLabel,
                //DetailsLabel,
                //BirdImage
            }
        };

        ScrollView scrollview = new ScrollView
        {
            Content = vStack
        };
        this.Content = scrollview;

    }

  
    void OnPickerSelectedIndexChanged (object sender, EventArgs e)
    {
        Picker picker = (Picker)sender;
        int selectedIndex = picker.SelectedIndex;
        Bird b = new Bird();
        if (selectedIndex != -1)
        {
            b = (Bird)picker.ItemsSource[selectedIndex];
            BirdNameLabel.Text = b.Name;
            BirdLocationLabel.Text = b.Location;
            DetailsLabel.Text = b.Details;
            BirdImage.Source = b.ImageUrl;
        }
    }
}
