// <copyright file="RegisterEffectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Registers a cheque, promissory note, accepted draft or payable bill in the vault.</summary>
public sealed record RegisterEffectCommand : ICommand<EffectDto>, ITransactionalRequest, IEffectDetailsBody
{
    /// <summary>Gets the kind of instrument.</summary>
    public Optional<string?> EffectType { get; init; }

    /// <summary>Gets the instrument number.</summary>
    public Optional<string?> EffectNumber { get; init; }

    /// <summary>Gets the issue date.</summary>
    public Optional<DateOnly?> IssueDate { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the day received (today by default).</summary>
    public Optional<DateOnly?> ReceivedOn { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the currency (EUR by default).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the customer of a receivable effect.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the supplier of a payable bill.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the schedule items the effect settles.</summary>
    public Optional<IReadOnlyList<EffectAllocationInput>?> Allocations { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PaymentPlace { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DomicileBankName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Abi { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Cab { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Iban { get; init; }

    /// <inheritdoc/>
    public Optional<string?> SwissIid { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Bic { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DrawerName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DraweeName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PayeeName { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> StampDutyDeclared { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ValueDays { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
