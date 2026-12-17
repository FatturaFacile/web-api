// <copyright file="ReceiveSubcontractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Receives processed quantity from a subcontractor.</summary>
public sealed record ReceiveSubcontractCommand : ICommand<SubcontractOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the subcontract order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the good quantity.</summary>
    public Optional<decimal?> GoodQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public Optional<decimal?> ScrapQuantity { get; init; }

    /// <summary>Gets the posting date, today by default.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }
}
