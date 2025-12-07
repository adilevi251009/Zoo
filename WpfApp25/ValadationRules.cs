using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp25
{
    using System;
    using System.Globalization;
    using System.Text.RegularExpressions;
    using System.Windows.Controls;

    // שם חיה בעברית, לפחות 3 אותיות
    public class NameRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string name = (value ?? "").ToString();
            if (name.Length < 3)
                return new ValidationResult(false, "השם חייב להיות בן לפחות 3 אותיות");
            if (!Regex.IsMatch(name, @"^[\u0590-\u05FF\s]+$"))
                return new ValidationResult(false, "השם חייב להיות בעברית");
            return ValidationResult.ValidResult;
        }
    }

    // משקל חייב להיות >0
    public class WeightRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (double.TryParse(value?.ToString(), out double w))
            {
                if (w > 0) return ValidationResult.ValidResult;
                return new ValidationResult(false, "המשקל חייב להיות חיובי");
            }
            return new ValidationResult(false, "משקל לא חוקי");
        }
    }

    // תאריך לידה חייב להיות קטן מהיום
    public class BirthDateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (DateTime.TryParse(value?.ToString(), out DateTime d))
            {
                if (d < DateTime.Now) return ValidationResult.ValidResult;
                return new ValidationResult(false, "תאריך הלידה חייב להיות בעבר");
            }
            return new ValidationResult(false, "תאריך לא חוקי");
        }
    }

    public class GenderRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return new ValidationResult(false, "יש לבחור מגדר");
            return ValidationResult.ValidResult;
        }
    }
}
