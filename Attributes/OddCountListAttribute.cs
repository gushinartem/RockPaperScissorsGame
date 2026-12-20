using System.ComponentModel.DataAnnotations;
using System.Collections;
namespace SuLiFa.Attributes
{
    public class OddCountListAttribute : ValidationAttribute
    {
        public OddCountListAttribute() : base("The number of items must be odd. Add one or delete one") { }

        public override bool IsValid(object? value)
        {
            if (value is null) return true;

            if(value is ICollection collection)
            {
                return collection.Count % 2 != 0;
            }
            return false;
        }
    }
}
