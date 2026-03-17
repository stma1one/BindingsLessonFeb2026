using BindingsLesson.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BindingsLesson.ViewModels
{
	internal class StudentPageViewModel:ObservableObject
	{
		public Student Student
		{
			get; set;
		}

		


		private string errMessage;
		public string ErrorMessage
		{
			get => errMessage;
			set
			{
				if (errMessage != value)
				{
					errMessage = value;
					OnPropertyChanged();
				}
			}
		}
		public bool IsNameNotValid
		{
			get => !ValidateName(Name);
		}

		private string name=string.Empty;
		public string Name
		{
			get { return name; }
			set { if (name != value)
					if (ValidateName(value))
						{
						
						Student.Name=value;				
					}
				name = value;
				OnPropertyChanged(nameof(IsNameNotValid));
				((Command)SetImageCommand).ChangeCanExecute();
			}
		}

		private bool ValidateName(string value)
		{
			if (value.Length > 4) {
				//ErrorMessage = string.Empty;
				return true; 
			
				}
			else
				ErrorMessage = "שם חייב להכיל לפחות 4 תווים";
			return false;
		}

		public ICommand SetImageCommand
		{
			get; private set;
		}
		public StudentPageViewModel()
		{
			SetImageCommand = new Command(SetImage,()=>Name.Length>4);
			Student = new Student()
			{
				Name =string.Empty,
				
			};
		}

		private void SetImage()
		{
			Student.ImageUrl = "dotnet_bot.png";
		}

	}
}
