// <copyright file="AmendSddMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Amends the debtor data or the reference of a mandate (a SEDA modification).</summary>
public sealed record AmendSddMandateCommand : ICommand<SddMandateDto>, ITransactionalRequest
{
    /// <summary>Gets the mandate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new reference.</summary>
    public Optional<string?> MandateReference { get; init; }

    /// <summary>Gets the new debtor name.</summary>
    public Optional<string?> DebtorName { get; init; }

    /// <summary>Gets the new debtor IBAN.</summary>
    public Optional<string?> DebtorIban { get; init; }

    /// <summary>Gets the new debtor BIC.</summary>
    public Optional<string?> DebtorBic { get; init; }

    /// <summary>Gets the new days of notice.</summary>
    public Optional<int?> NoticeDays { get; init; }
}
