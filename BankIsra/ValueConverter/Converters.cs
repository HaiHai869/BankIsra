using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfValidation
{
    public class GenderConverter : IValueConverter
    {
        // Converts from stored value ("F"/"M") to display value ("Female"/"Male")
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            string gender = value.ToString();

            if (gender == "F")
                return "Female";
            else if (gender == "M")
                return "Male";
            else
                return gender;
        }

        // Converts from display value ("Female"/"Male") to stored value ("F"/"M")
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            string gender = value.ToString();

            if (gender == "Female")
                return "F";
            else if (gender == "Male")
                return "M";
            else
                return gender;
        }
    }
}

