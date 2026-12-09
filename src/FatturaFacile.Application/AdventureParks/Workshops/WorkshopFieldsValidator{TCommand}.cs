// <copyright file="WorkshopFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// The rules shared by the commands that write workshops.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class WorkshopFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : WorkshopFields
{
    private const decimal PriceMax = 9999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkshopFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the numbers must be present; otherwise they only cannot be emptied.</param>
    protected WorkshopFieldsValidator(bool isCreate)
    {
        Number(c => c.DurationMinutes, "duration_minutes", 10, 720, isCreate);
        Number(c => c.MaxParticipants, "max_participants", 1, 500, isCreate);
        _ = RuleFor(c => c.PricePerStudent.Value)
            .NotNull()
            .WithMessage("The price per student field is required.")
            .When(c => isCreate || c.PricePerStudent.HasValue)
            .OverridePropertyName("price_per_student");
        _ = RuleFor(c => c.PricePerStudent.Value)
            .Must(value => value is null or (>= 0m and <= PriceMax))
            .WithMessage("The price per student field must be between 0 and 9999.")
            .OverridePropertyName("price_per_student");
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .WithMessage("The is active field must be true or false.")
            .When(c => c.IsActive.HasValue)
            .OverridePropertyName("is_active");
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            CheckLengths(command.NameTranslations.Value, "name_translations", EducationalWorkshop.NameMaxLength, context);
            CheckLengths(command.DescriptionTranslations.Value, "description_translations", EducationalWorkshop.DescriptionMaxLength, context);
        });
    }

    private static void CheckLengths(IReadOnlyDictionary<string, string?>? texts, string field, int max, ValidationContext<TCommand> context)
    {
        foreach (var (language, text) in texts ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            if (text?.Length > max)
            {
                context.AddFailure($"{field}.{language}", $"The text must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }

    private void Number(Func<TCommand, Optional<int?>> get, string field, int minimum, int maximum, bool isCreate)
    {
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field is required.")
            .When(c => isCreate || get(c).HasValue)
            .OverridePropertyName(field);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null || (value >= minimum && value <= maximum))
            .WithMessage($"The {Label(field)} field must be between {minimum.ToString(CultureInfo.InvariantCulture)} and {maximum.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName(field);
    }
}
