// <copyright file="CreateSddMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Registers a signed mandate.</summary>
public sealed record CreateSddMandateCommand : ICommand<SddMandateDto>, ITransactionalRequest
{
    /// <summary>Gets the debtor customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the creditor account.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the reference.</summary>
    public Optional<string?> MandateReference { get; init; }

    /// <summary>Gets the scheme.</summary>
    public Optional<string?> Scheme { get; init; }

    /// <summary>Gets the sequence mode.</summary>
    public Optional<string?> SequenceMode { get; init; }

    /// <summary>Gets the signature day.</summary>
    public Optional<DateOnly?> SignatureDate { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>Gets the debtor name.</summary>
    public Optional<string?> DebtorName { get; init; }

    /// <summary>Gets the debtor IBAN.</summary>
    public Optional<string?> DebtorIban { get; init; }

    /// <summary>Gets the debtor BIC.</summary>
    public Optional<string?> DebtorBic { get; init; }

    /// <summary>Gets the creditor identifier.</summary>
    public Optional<string?> CreditorIdentifier { get; init; }

    /// <summary>Gets the days of notice.</summary>
    public Optional<int?> NoticeDays { get; init; }
}
