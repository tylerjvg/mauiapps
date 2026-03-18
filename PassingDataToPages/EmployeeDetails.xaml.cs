namespace PassingDataToPages;

public partial class EmployeeDetails : ContentPage
{
	Label showSelectedEmp;
	Entry enterEmpId;
	Entry enterFirstName;
	Entry enterLastName;

    public EmployeeDetails(int index=-1)
	{
		//InitializeComponent();
		showSelectedEmp = new Label
		{
			HorizontalOptions = LayoutOptions.Center,
			BackgroundColor = Colors.Beige,
			TextColor = Colors.Black
			
		};

		enterEmpId = new Entry
		{
			HorizontalOptions = LayoutOptions.Center,
			BackgroundColor = Colors.LightBlue,
			TextColor = Colors.Black,
			Placeholder = "Employee ID"
		};

		enterFirstName = new Entry
		{
			HorizontalOptions = LayoutOptions.Center,
			BackgroundColor = Colors.LightBlue,
			TextColor = Colors.Black,
			Placeholder = "First Name"
		};
		enterLastName = new Entry
		{
			HorizontalOptions = LayoutOptions.Center,
			BackgroundColor = Colors.LightBlue,
			TextColor = Colors.Black,
			Placeholder = "Last Name"
		};

		Button AddNewEmp = new Button
		{
			HorizontalOptions = LayoutOptions.Center,
			Text = "Enter new employee"
		};

		AddNewEmp.Clicked += onAddNewEmpBtnClicked;

		if (index > -1)
		{
			showSelectedEmp.Text = "Select Employee from previous page: " + GlobalData.employeeList[index].FName 
				+ " " + GlobalData.employeeList[index].LName + " " 
				+ "having an employee ID of " + GlobalData.employeeList[index].EmpId;
		}
		else
		{
			showSelectedEmp.Text = "No record selected, retard";
		}

		VerticalStackLayout stack = new VerticalStackLayout
		{
			Padding = 15,
			Children =
			{
				showSelectedEmp,
				enterEmpId,
				enterFirstName, 
				enterLastName,
				AddNewEmp
			}
		};
		this.Content = stack;
	}

	public void onAddNewEmpBtnClicked(object sender, EventArgs e)
	{
		BuildEmployeeList.addEmployeeToList(Convert.ToInt32(enterEmpId.Text),
			enterFirstName.Text, enterLastName.Text);
	}
}