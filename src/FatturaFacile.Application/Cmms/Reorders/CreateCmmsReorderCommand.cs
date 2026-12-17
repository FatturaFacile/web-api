// <copyright file="CreateCmmsReorderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Asks by hand for the reorder of a spare part.</summary>
public sealed record CreateCmmsReorderCommand : ICommand<CmmsReorderRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the spare part.</summary>
    public Guid? SparePartId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
