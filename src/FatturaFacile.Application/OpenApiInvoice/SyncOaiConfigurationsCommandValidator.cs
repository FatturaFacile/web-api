// <copyright file="SyncOaiConfigurationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="SyncOaiConfigurationsCommand"/>.</summary>
public sealed class SyncOaiConfigurationsCommandValidator : AbstractValidator<SyncOaiConfigurationsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncOaiConfigurationsCommandValidator"/> class.</summary>
    public SyncOaiConfigurationsCommandValidator()
    {
        _ = RuleFor(c => c.Country)
            .Must(v => OaiCountries.Configurable.Contains(v, StringComparer.Ordinal))
            .When(c => c.Country is not null)
            .WithMessage("The selected country is invalid.")
            .OverridePropertyName("country");
    }
}
