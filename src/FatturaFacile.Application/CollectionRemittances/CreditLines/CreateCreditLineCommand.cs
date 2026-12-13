// <copyright file="CreateCreditLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Creates a credit line.</summary>
public sealed record CreateCreditLineCommand : ICommand<CreditLineDto>, ITransactionalRequest, ICreditLineBody
{
    /// <summary>Gets the bank account.</summary>
    public Optional<Guid?> CompanyBankAccountId { get; init; }

    /// <summary>Gets the facility.</summary>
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
