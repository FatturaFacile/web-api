// <copyright file="ICreditLineBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>The changeable fields of a credit line.</summary>
public interface ICreditLineBody
{
    /// <summary>Gets the granted limit.</summary>
    public Optional<decimal?> GrantedLimitAmount { get; }

    /// <summary>Gets the yearly interest rate.</summary>
    public Optional<decimal?> InterestRatePercentage { get; }

    /// <summary>Gets the commission.</summary>
    public Optional<decimal?> CommissionFeeAmount { get; }

    /// <summary>Gets the advanced share.</summary>
    public Optional<decimal?> AdvancePercentage { get; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; }

    /// <summary>Gets the activation flag.</summary>
    public Optional<bool?> IsActive { get; }
}
