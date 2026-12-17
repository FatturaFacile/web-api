// <copyright file="ExecuteCutoverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Releases the revisions of a signed off order and applies the stock disposition.</summary>
public sealed record ExecuteCutoverCommand : ICommand<ChangeOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets a value indicating whether the cutover is immediate.</summary>
    public Optional<bool?> ForceImmediateSafetyCutover { get; init; }

    /// <summary>Gets the first lot or serial with the change.</summary>
    public Optional<string?> LotSerialCutoverCode { get; init; }
}
