// <copyright file="GenerateDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Generates the Betreibung dossier of a Swiss customer in one step.</summary>
public sealed record GenerateDossierCommand : ICommand<DossierDto>, ITransactionalRequest
{
    /// <summary>Gets the debtor.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the overdue open items of the claim, at least one.</summary>
    public Optional<IReadOnlyList<string>?> ReceivableItemIds { get; init; }

    /// <summary>Gets the competent enforcement office; found from the postal code of the debtor when omitted.</summary>
    public Optional<Guid?> OfficeId { get; init; }

    /// <summary>Gets the language of the request: it, en, de or fr; German by default.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets the day the claim is calculated to; today by default.</summary>
    public Optional<DateOnly?> AsOf { get; init; }
}
