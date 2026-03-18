namespace TabbedPageEx;

public partial class FirstPage : ContentPage
{
	public FirstPage()
	{
		//InitializeComponent();
		Label pageTitle = new Label
		{
			Text = "this is page 1"
		};
		this.Content = pageTitle;
	}
}