// <copyright file="SaveProvisionRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="SaveProvisionRatesCommand"/> (Laravel "SaveProvisionRatesRequest"): at least one rate is required and
/// the rate of every aging bucket is between 0 and 100. The types of the values are checked while the body is read.
/// </summary>
public sealed class SaveProvisionRatesCommandValidator : AbstractValidator<SaveProvisionRatesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveProvisionRatesCommandValidator"/> class.
    /// </summary>
    public SaveProvisionRatesCommandValidator()
    {
        _ = RuleFor(c => c.Rates.Value)
            .Must(rates => rates is { Count: > 0 })
            .WithMessage("The rates field is required.")
            .OverridePropertyName("rates");
        _ = RuleFor(c => c.Rates.Value)
            .Custom((rates, context) =>
            {
                foreach (var key in BucketKeys())
                {
                    if (rates is not null && rates.TryGetValue(key, out var rate) && !ProvisionRates.IsValid(rate))
                    {
                        context.AddFailure($"rates.{key}", $"The rates.{key} field must be between 0 and 100.");
                    }
                }
            });
    }

    private static IEnumerable<string> BucketKeys() => ReceivableAgingReader.Engine().Buckets.Select(b => b.Key);
}
