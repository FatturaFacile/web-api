// <copyright file="ItalianVatExporterPlafondValidator{TRequest}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The rules of the exporter plafond parameters.
/// </summary>
/// <typeparam name="TRequest">The request.</typeparam>
public abstract class ItalianVatExporterPlafondValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : IItalianVatExporterPlafondRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatExporterPlafondValidator{TRequest}"/> class.
    /// </summary>
    protected ItalianVatExporterPlafondValidator()
    {
        _ = RuleFor(r => r.Mode)
            .Must(mode => mode is null || ItalianVatPlafondModes.All.Contains(mode, StringComparer.Ordinal))
            .WithMessage("The selected mode is invalid.")
            .OverridePropertyName("mode");

        // The periods reach one year before and one month after the date.
        _ = RuleFor(r => r.AsOf)
            .Must(asOf => asOf is not { } day || day.Year is >= 2 and <= 9998)
            .WithMessage("The as of field must be a valid date.")
            .OverridePropertyName("as_of");
    }
}
