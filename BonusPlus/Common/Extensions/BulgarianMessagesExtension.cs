using Microsoft.AspNetCore.Mvc;

namespace BonusPlus.Common.Extensions
{
    public static class BulgarianMessagesExtension
    {
        // Съобщенията, когато въведената стойност не може да се превърне в число или дата.
        public static void UseBulgarianMessages(this MvcOptions options)
        {
            var messages = options.ModelBindingMessageProvider;
            messages.SetValueMustNotBeNullAccessor(_ => "Полето е задължително.");
            messages.SetMissingBindRequiredValueAccessor(_ => "Полето е задължително.");
            messages.SetValueMustBeANumberAccessor(field => $"Полето „{field}“ трябва да е число.");
            messages.SetNonPropertyValueMustBeANumberAccessor(() => "Стойността трябва да е число.");
            messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Стойността „{value}“ не е валидна за полето „{field}“.");
            messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"Стойността „{value}“ не е валидна.");
            messages.SetUnknownValueIsInvalidAccessor(field => $"Стойността на полето „{field}“ не е валидна.");
            messages.SetValueIsInvalidAccessor(value => $"Стойността „{value}“ не е валидна.");
        }
    }
}
