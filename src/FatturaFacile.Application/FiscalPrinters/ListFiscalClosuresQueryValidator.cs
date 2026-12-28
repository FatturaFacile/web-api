// <copyright file="ListFiscalClosuresQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates <see cref="ListFiscalClosuresQuery"/>.</summary>
public sealed class ListFiscalClosuresQueryValidator : AbstractValidator<ListFiscalClosuresQuery>
{
    private static readonly string[] Statuses =
        [FiscalTransmissionStatuses.Pending, FiscalTransmissionStatuses.Transmitted, FiscalTransmissionStatuses.Accepted, FiscalTransmissionStatuses.Rejected];

    /// <summary>Initializes a new instance of the <see cref="ListFiscalClosuresQueryValidator"/> class.</summary>
    public ListFiscalClosuresQueryValidator()
    {
        _ = RuleFor(q => q.TransmissionStatus).Must(v => v is null || Statuses.Contains(v, StringComparer.Ordinal)).OverridePropertyName("transmission_status");
        _ = RuleFor(q => q.To).Must((q, v) => v is null || q.From is null || v >= q.From).OverridePropertyName("to");
        _ = RuleFor(q => q.Page).GreaterThan(0).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
    }
}
