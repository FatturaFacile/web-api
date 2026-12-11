// <copyright file="RegisterContractTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// The renewal and notice terms of a contract, shared by the creation of a contract and the change of its terms. A term that was not
/// sent is left as it is.
/// </summary>
public abstract record RegisterContractTerms
{
    /// <summary>Gets whether the contract renews itself.</summary>
    public Optional<bool?> AutoRenew { get; init; }

    /// <summary>Gets the notice period in days (0 to 3650).</summary>
    public Optional<int?> NoticePeriodDays { get; init; }

    /// <summary>Gets the renewal term in months (1 to 600).</summary>
    public Optional<int?> RenewalTermMonths { get; init; }

    /// <summary>Gets the days before the end that raise an alert (0 to 3650).</summary>
    public Optional<int?> AlertDaysBefore { get; init; }
}
