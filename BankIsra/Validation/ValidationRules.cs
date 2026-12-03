using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace WpfValidation
{
    /// <summary>
    /// Validates that the date entered is in the future.
    /// </summary>
    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            try
            {
                // FIX: a TextBox gives the rule a *string*, so the old check "value is DateTime" was never true
                // and the rule never rejected anything.
                DateTime date;
                if (value is DateTime dt)
                    date = dt;
                else if (!DateTime.TryParse(value as string, cultureInfo, DateTimeStyles.None, out date))
                    return new ValidationResult(false, "Invalid date format.");

                if (date.Date <= DateTime.Today)
                {
                    return new ValidationResult(false, "Please enter a future date.");
                }
                return ValidationResult.ValidResult;
            }
            catch (Exception e)
            {
                return new ValidationResult(false, "Invalid date: " + e.Message);
            }
        }
    }

    /// <summary>
    /// Validates that a name contains only letters and spaces.
    /// </summary>
    public class NameRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            try
            {
                string name = value as string;

                if (string.IsNullOrWhiteSpace(name))
                    return new ValidationResult(false, "Name is required.");

                if (!Regex.IsMatch(name, @"^[\p{L}\s]+$"))
                    return new ValidationResult(false, "Name can only contain letters and spaces.");

                return ValidationResult.ValidResult;
            }
            catch (Exception e)
            {
                return new ValidationResult(false, "Invalid input: " + e.Message);
            }
        }
    }

    /// <summary>
    /// Validates that a string is a valid 9-digit ID number (not an age).
    /// </summary>
    public class IDNumberRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            try
            {
                string id = value as string;

                if (string.IsNullOrWhiteSpace(id))
                    return new ValidationResult(false, "ID is required.");

                if (!Regex.IsMatch(id, @"^\d{9}$"))
                    return new ValidationResult(false, "ID must be exactly 9 digits.");

                return ValidationResult.ValidResult;
            }
            catch (Exception e)
            {
                return new ValidationResult(false, "Invalid input: " + e.Message);
            }
        }
    }

    /// <summary>
    /// Validates that the email address is in a correct format.
    /// </summary>
    public class EmailRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value as string))
                    return new ValidationResult(false, "Email is required.");

                string email = (value as string).Trim();
                MailAddress address = new MailAddress(email);

                // "John <a@b.com>" is accepted by MailAddress - require a plain address
                if (address.Address != email)
                    return new ValidationResult(false, "Invalid email format.");

                return ValidationResult.ValidResult;
            }
            catch (FormatException)
            {
                return new ValidationResult(false, "Invalid email format.");
            }
        }
    }
    public class PasswordValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string password = value as string ?? string.Empty;

            if (password.Length < 6)
                return new ValidationResult(false, "Password must be at least 6 characters long.");

            int letterCount = password.Count(char.IsLetter);

            if (letterCount < 2)
                return new ValidationResult(false, "Password must contain at least 2 letters.");

            return ValidationResult.ValidResult;
        }
    }

}
