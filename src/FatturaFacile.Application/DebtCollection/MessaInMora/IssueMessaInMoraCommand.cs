// <copyright file="IssueMessaInMoraCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.MessaInMora;

/// <summary>
/// Issues the Italian formal notice of default (messa in mora, D.Lgs. 231/2002) for overdue items of an Italian customer, posts its interest
/// and fee to the customer ledger and, when asked, sends it by certified e-mail (PEC).
/// </summary>
public sealed record IssueMessaInMoraCommand : ICommand<NoticeDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the overdue open items, at least one.</summary>
    public Optional<IReadOnlyList<string>?> ReceivableItemIds { get; init; }

    /// <summary>Gets a value indicating whether the notice is sent by PEC at once.</summary>
    public Optional<bool?> SendPec { get; init; }

    /// <summary>Gets the language: it, en, de or fr; the document language of the customer by default.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets the date of issue; today by default.</summary>
    public Optional<DateOnly?> AsOf { get; init; }
}
