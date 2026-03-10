using BindingsLesson.Models;

namespace BindingsLesson.Views;

public partial class StudentPage : ContentPage
{
	private Student student;
	public StudentPage()
	{
		student = new Student()
		{ Name = "טל", ImageUrl = "dotnet_bot.png" };
		InitializeComponent();
		BindingContext = student;
	
	}

	private void Button_Clicked(object sender, EventArgs e)
	{
		Console.WriteLine(student.Name);
		student.Name = "Kuki";
	}
}