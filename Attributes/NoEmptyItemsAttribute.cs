using System.ComponentModel.DataAnnotations;

namespace SuLiFa.Attributes
{
    public class NoEmptyMovesAttribute : ValidationAttribute
    {
        public NoEmptyMovesAttribute() : base("Move's name can't be empty") { }


        public override bool IsValid(object? value)
        {
            if (value is null) return true;

            if( value is ICollection<string> collection)
            {
                return collection.All(x => !string.IsNullOrWhiteSpace(x));
            }
            return false;
        }
    }
}
