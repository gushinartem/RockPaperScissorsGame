using System.ComponentModel.DataAnnotations;

namespace SuLiFa.Attributes
{
    public class UniqueMovesAttribute : ValidationAttribute
    {
        public UniqueMovesAttribute()  : base("The moves has to be disctinct"){ }

        public override bool IsValid(object? value)
        {
            if (value is null) return true;

            if(value is ICollection<string> collection)
            {
                return collection.Select(x => x?.Trim() ?? "").Distinct(StringComparer.OrdinalIgnoreCase).Count() == collection.Count;
            }
            return false;
        }
    }
}
