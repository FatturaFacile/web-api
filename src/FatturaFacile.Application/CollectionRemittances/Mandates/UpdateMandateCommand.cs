// <copyright file="UpdateMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Changes a mandate that is not active.</summary>
public sealed record UpdateMandateCommand : ICommand<MandateDto>, ITransactionalRequest, IMandateBody
{
    /// <summary>Gets the mandate.</summary>
    public Guid Id { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CustomerId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CompanyBankAccountId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> SchemeType { get; init; }

    /// <inheritdoc/>
    public Optional<string?> UniqueMandateReference { get; init; }

    /// <inheritdoc/>
    public Optional<string?> CreditorIdentifier { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DebtorIban { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DebtorBic { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DebtorName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DebtorAddress { get; init; }

    /// <inheritdoc/>
    public Optional<string?> SequenceType { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> SignedAt { get; init; }

    /// <inheritdoc/>
    public Optional<string?> EsrQrrReferencePrefix { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> BankMandateRegistered { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> DebtorIsBusiness { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> EbillDirectDebitActive { get; init; }

    /// <inheritdoc/>
    public Optional<string?> EbillTransitionStatus { get; init; }
}
