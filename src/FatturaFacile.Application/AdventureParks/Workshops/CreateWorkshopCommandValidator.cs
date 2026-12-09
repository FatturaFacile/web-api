// <copyright file="CreateWorkshopCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Validates a new workshop.
/// </summary>
public sealed partial class CreateWorkshopCommandValidator : WorkshopFieldsValidator<CreateWorkshopCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateWorkshopCommandValidator"/> class.
    /// </summary>
    public CreateWorkshopCommandValidator()
        : base(isCreate: true)
    {
        _ = RuleFor(c => c.Code.Value)
            .Must(value => value is not null && CodePattern.IsMatch(value))
            .WithMessage("The code field must hold 2 to 40 letters, digits or underscores.")
            .OverridePropertyName("code");
    }

    [GeneratedRegex(@"^[A-Za-z0-9_]{2,40}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }
}
