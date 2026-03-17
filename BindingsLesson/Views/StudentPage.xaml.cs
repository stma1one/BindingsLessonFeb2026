using BindingsLesson.Models;
using BindingsLesson.ViewModels;

namespace BindingsLesson.Views;

public partial class StudentPage : ContentPage
{
	
	public StudentPage()
	{
		InitializeComponent();
		BindingContext =new StudentPageViewModel();
	
	}

	
}