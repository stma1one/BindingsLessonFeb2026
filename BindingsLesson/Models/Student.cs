using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BindingsLesson.Models
{
	internal class Student:INotifyPropertyChanged
	{
		private string _name;
		private string _imageUrl;
		public string Name
		{
			get=>_name; 
			set
			{
				if (_name != value)
				{ _name = value; 
				OnPropertyChanged();
				} 
			}
		}
		public string ImageUrl
		{
			get => _imageUrl;
			set
			{
				if (_imageUrl != value)
				{
					_imageUrl = value;
					OnPropertyChanged();
				}
				;
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public void OnPropertyChanged([CallerMemberName] string? propertyName=null)
		{
			PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));
		}

	}
}
