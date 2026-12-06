// <copyright file="SupplierContractInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The fields of a contract in a registration or an update request (Laravel "StoreSupplierContractRequest" and
/// "UpdateSupplierContractRequest"). An absent field is left alone by an update.
/// </summary>
public sealed record SupplierContractInput
{
    /// <summary>
    /// Gets the supplier (required on registration; an update ignores it, as the supplier never changes).
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the contract number.
    /// </summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the contract type.
    /// </summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>
    /// Gets the status (default draft).
    /// </summary>
    public Optional<string?> Status { get; init; }

    /// <summary>
    /// Gets the first day of the contract.
    /// </summary>
    public Optional<DateOnly?> StartsAt { get; init; }

    /// <summary>
    /// Gets the last day of the contract.
    /// </summary>
    public Optional<DateOnly?> EndsAt { get; init; }

    /// <summary>
    /// Gets the ceiling of the agreement.
    /// </summary>
    public Optional<decimal?> TotalCommittedAmount { get; init; }

    /// <summary>
    /// Gets the consumed amount.
    /// </summary>
    public Optional<decimal?> ConsumedAmount { get; init; }

    /// <summary>
    /// Gets the guaranteed minimum spend.
    /// </summary>
    public Optional<decimal?> MinimumSpendAmount { get; init; }

    /// <summary>
    /// Gets the percentage of the ceiling from which the balance warns.
    /// </summary>
    public Optional<decimal?> AlertThresholdPercent { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public Optional<string?> PaymentTermsCode { get; init; }

    /// <summary>
    /// Gets the incoterm.
    /// </summary>
    public Optional<string?> Incoterms { get; init; }
}
