namespace TabbedPageEx;

public partial class SecondPage : ContentPage
{
	public SecondPage()
	{
		//InitializeComponent();
		Label pageTitle = new Label
		{
			Text = "this is page 2"
		};
		this.Content = pageTitle;
	}
}