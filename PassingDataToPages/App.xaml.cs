namespace PassingDataToPages
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //MainPage = new AppShell();
            BuildEmployeeList.MakeEmployeeList();
            MainPage = new NavigationPage(new MainPage());
        }
    }
}
