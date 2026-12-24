// <copyright file="LinkCustomsInvoicesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Links invoices to the declaration that clears them.</summary>
public sealed record LinkCustomsInvoicesCommand : ICommand<CustomsDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoices; an entry that is not an identifier is <see langword="null"/>.</summary>
    public IReadOnlyList<Guid?>? InvoiceIds { get; init; }
}
