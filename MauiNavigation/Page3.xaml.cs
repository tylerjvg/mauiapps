namespace MauiNavigation;

public partial class Page3 : ContentPage
{
	public Page3()
	{
		//InitializeComponent();
		Label page3Label = new Label
		{
			Text = "this is page 3"
		};

		VerticalStackLayout vstack = new VerticalStackLayout
		{
			Children =
			{
				page3Label
			}
		};
		this.Content = vstack;

	}
}