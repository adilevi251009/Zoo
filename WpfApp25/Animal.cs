using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp25
{
    public class Animal : INotifyPropertyChanged
    {
        private string name;
        private string type;
        private double weight;
        private DateTime birthDate;
        private string gender;

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string Type
        {
            get => type;
            set { type = value; OnPropertyChanged(nameof(Type)); }
        }

        public double Weight
        {
            get => weight;
            set { weight = value; OnPropertyChanged(nameof(Weight)); }
        }

        public DateTime BirthDate
        {
            get => birthDate;
            set { birthDate = value; OnPropertyChanged(nameof(BirthDate)); }
        }

        public string Gender
        {
            get => gender;
            set { gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
