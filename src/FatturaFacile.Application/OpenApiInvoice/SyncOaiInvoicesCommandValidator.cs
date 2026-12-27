// <copyright file="SyncOaiInvoicesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="SyncOaiInvoicesCommand"/>.</summary>
public sealed class SyncOaiInvoicesCommandValidator : AbstractValidator<SyncOaiInvoicesCommand>
{
    private static readonly string[] States = [OaiInvoiceStates.New, OaiInvoiceStates.Sent, OaiInvoiceStates.Received, OaiInvoiceStates.Done, OaiInvoiceStates.Error];
    private static readonly string[] Directions = ["incoming", "outgoing"];

    /// <summary>Initializes a new instance of the <see cref="SyncOaiInvoicesCommandValidator"/> class.</summary>
    public SyncOaiInvoicesCommandValidator()
    {
        _ = RuleFor(c => c.Country)
            .Must(c => string.IsNullOrEmpty(c) || OaiCountries.Configurable.Contains(c, StringComparer.Ordinal))
            .WithMessage("The selected country is invalid.");
        _ = RuleFor(c => c.FiscalId).MaximumLength(40);
        _ = RuleForEach(c => c.State).Must(s => States.Contains(s, StringComparer.Ordinal)).WithMessage("The selected state is invalid.");
        _ = RuleForEach(c => c.Direction).Must(d => Directions.Contains(d, StringComparer.Ordinal)).WithMessage("The selected direction is invalid.");
    }
}
