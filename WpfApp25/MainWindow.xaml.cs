using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp25
{
    public partial class MainWindow : Window
    {
        List<Animal> animalList = new List<Animal>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddAnimal(object sender, RoutedEventArgs e)
        {
            bool isValid = true;

            // איפוס הודעות קודם
            txtNameError.Text = "";
            txtWeightError.Text = "";
            txtBirthDateError.Text = "";
            txtTypeError.Text = "";
            txtGeneralMessage.Text = "";

            // Validate Name
            NameRule nameRule = new NameRule();
            ValidationResult resultName = nameRule.Validate(txtName.Text, CultureInfo.CurrentCulture);
            if (!resultName.IsValid)
            {
                txtNameError.Text = resultName.ErrorContent.ToString();
                isValid = false;
            }

            // Validate Weight
            WeightRule weightRule = new WeightRule();
            ValidationResult resultWeight = weightRule.Validate(txtWeight.Text, CultureInfo.CurrentCulture);
            if (!resultWeight.IsValid)
            {
                txtWeightError.Text = resultWeight.ErrorContent.ToString();
                isValid = false;
            }

            // Validate BirthDate
            BirthDateRule birthRule = new BirthDateRule();
            ValidationResult resultBirth = birthRule.Validate(dpBirthDate.SelectedDate, CultureInfo.CurrentCulture);
            if (!resultBirth.IsValid)
            {
                txtBirthDateError.Text = resultBirth.ErrorContent.ToString();
                isValid = false;
            }

            // Validate Type
            if (string.IsNullOrWhiteSpace(txtType.Text))
            {
                txtTypeError.Text = "הסוג לא יכול להיות ריק";
                isValid = false;
            }

            // Validate Gender
            string gender = (cmbGender.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (string.IsNullOrEmpty(gender))
            {
                txtGeneralMessage.Foreground = System.Windows.Media.Brushes.Red;
                txtGeneralMessage.Text = "אנא בחר מגדר";
                isValid = false;
            }

            if (isValid)
            {
                Animal a = new Animal()
                {
                    Name = txtName.Text,
                    Type = txtType.Text,
                    Weight = double.Parse(txtWeight.Text),
                    BirthDate = dpBirthDate.SelectedDate.Value,
                    Gender = gender
                };
                animalList.Add(a);
                txtGeneralMessage.Foreground = System.Windows.Media.Brushes.Green;
                txtGeneralMessage.Text = "חיה נוספה בהצלחה!";

                // איפוס השדות
                txtName.Text = "";
                txtType.Text = "";
                txtWeight.Text = "";
                dpBirthDate.SelectedDate = null;
                cmbGender.SelectedIndex = -1;
            }
            else
            {
                txtGeneralMessage.Foreground = System.Windows.Media.Brushes.Red;
                txtGeneralMessage.Text = "לא ניתן להוסיף בעל חיים. תקן את השגיאות";
            }
        }

        private void ShowAnimals(object sender, RoutedEventArgs e)
        {
            if (animalList.Count == 0)
            {
                txtGeneralMessage.Foreground = System.Windows.Media.Brushes.Red;
                txtGeneralMessage.Text = "אין חיות להראות";
                return;
            }

            string allAnimals = "";
            foreach (var a in animalList)
            {
                allAnimals += $"{a.Name}, {a.Type}, {a.Weight}, {a.BirthDate:d}, {a.Gender}\n";
            }

            txtGeneralMessage.Foreground = System.Windows.Media.Brushes.Black;
            txtGeneralMessage.Text = allAnimals;
        }
    }
}