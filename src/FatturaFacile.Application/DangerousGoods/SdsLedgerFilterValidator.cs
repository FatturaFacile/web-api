// <copyright file="SdsLedgerFilterValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The rules of the filters of the dispatch ledger, shared by the list and the export.</summary>
/// <typeparam name="T">The request that carries the filters.</typeparam>
public abstract class SdsLedgerFilterValidator<T> : AbstractValidator<T>
{
    /// <summary>Initializes a new instance of the <see cref="SdsLedgerFilterValidator{T}"/> class.</summary>
    /// <param name="filter">Reads the filters of the request.</param>
    protected SdsLedgerFilterValidator(Func<T, SdsLedgerFilter> filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        _ = RuleFor(q => filter(q).Status).Must(s => s is null || AdrValues.DeliveryStatuses.Contains(s, StringComparer.Ordinal))
            .OverridePropertyName("status").WithMessage("The selected status is invalid.");
        _ = RuleFor(q => filter(q).Trigger).Must(t => t is null || AdrValues.SdsTriggers.Contains(t, StringComparer.Ordinal))
            .OverridePropertyName("trigger").WithMessage("The selected trigger is invalid.");
        _ = RuleFor(q => filter(q).To).Must((q, to) => to is null || filter(q).From is not { } from || to >= from)
            .OverridePropertyName("to").WithMessage("The to field must be a date after or equal to from.");
    }
}
