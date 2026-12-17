// <copyright file="BudgetOverridePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Adds the date dependent figures to an override.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class BudgetOverridePresenter(IMapper mapper, IDateTimeProvider clock)
{
    /// <summary>Builds the representation of an override.</summary>
    /// <param name="value">The override.</param>
    /// <returns>The representation.</returns>
    public BudgetOverrideDto Present(BudgetOverride value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var approved = string.Equals(value.Status, BudgetOverrideStatuses.Approved, StringComparison.Ordinal);
        return mapper.Map<BudgetOverrideDto>(value) with
        {
            RemainingAmount = BudgetNumbers.Amount(approved ? value.RemainingAmount : 0m),
            IsExpired = approved && value.ValidUntil < DateOnly.FromDateTime(clock.UtcNow),
        };
    }
}
