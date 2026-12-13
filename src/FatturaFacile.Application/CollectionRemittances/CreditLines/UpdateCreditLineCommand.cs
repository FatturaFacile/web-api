// <copyright file="UpdateCreditLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Changes a credit line; the bank account and the facility are fixed.</summary>
public sealed record UpdateCreditLineCommand : ICommand<CreditLineDto>, ITransactionalRequest, ICreditLineBody
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the refused bank account.</summary>
    public Optional<Guid?> CompanyBankAccountId { get; init; }

    /// <summary>Gets the refused facility.</summary>
    public Optional<string?> FacilityType { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> GrantedLimitAmount { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> InterestRatePercentage { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> CommissionFeeAmount { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> AdvancePercentage { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Currency { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }
}
