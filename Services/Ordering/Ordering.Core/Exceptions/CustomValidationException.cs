using FluentValidation.Results;

namespace Ordering.Core.Exceptions
{
    public class CustomValidationException:ApplicationException
    {
        public Dictionary<string, string[]> Errors { get; set; } = new();

        public CustomValidationException():base("One or many validation errors were occured")
        {
            
        }

        public CustomValidationException(IEnumerable<ValidationFailure> failures):this()
        {
            Errors=failures.GroupBy(x=>x.PropertyName,e=>e.ErrorMessage)
                .ToDictionary(k=>k.Key, failureGroup=>failureGroup.ToArray())
        }
    }
}
