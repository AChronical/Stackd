using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Stackd.Entities.ValidationUtilities
{
    public class StackdDateAttribute : ValidationAttribute
    {
        //Anica Janjic 991799177
        //This is used to create the validation to ensure the current date is always selectted for submission for tickets
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dateTime)
            {
                if (dateTime.Date == DateTime.Today)
                {
                    return ValidationResult.Success;
                }
            }
            
            if (value is DateOnly date)
            {
                if (date == DateOnly.FromDateTime(DateTime.Today))
                {
                    return ValidationResult.Success;
                }
            }
            return new ValidationResult(ErrorMessage ?? "Publication date must be today's date.");
        }
    }
}
