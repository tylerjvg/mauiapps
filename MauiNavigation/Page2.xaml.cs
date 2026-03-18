namespace MauiNavigation;

public partial class Page2 : ContentPage
{
	public Page2()
	{
		//InitializeComponent();
		Label page2Label = new Label
		{
			Text = "We are on page 2",
			HorizontalOptions = LayoutOptions.Center
		};

		VerticalStackLayout vstack = new VerticalStackLayout
		{
			Children =
			{
				page2Label
			}
		};
		this.Content = vstack;
	}
}