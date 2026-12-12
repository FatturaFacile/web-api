// <copyright file="CompleteWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Completes or updates the reconditioning work order of a refurbished item
/// ("POST /api/v1/returns/refurbished-items/{id}/complete-work-order").
/// </summary>
public sealed record CompleteWorkOrderCommand : ICommand<RefurbishedItemDto>, ITransactionalRequest
{
    /// <summary>Gets the refurbished item.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the status of the work order (default "completed").</summary>
    public Optional<string?> WorkOrderStatus { get; init; }

    /// <summary>Gets the steps of the work order (the old steps stay when none are sent).</summary>
    public Optional<JsonElement?> WorkOrderSteps { get; init; }

    /// <summary>Gets the cost of the reconditioning (the old cost stays when none is sent).</summary>
    public Optional<decimal?> RefurbishmentCost { get; init; }

    /// <summary>Gets the sale price suggested (the old price stays when none is sent).</summary>
    public Optional<decimal?> SuggestedSalePrice { get; init; }

    /// <summary>Gets whether the unit is available afterwards (default true).</summary>
    public Optional<bool?> IsAvailable { get; init; }

    /// <summary>Gets the notes (the old notes stay when none are sent).</summary>
    public Optional<string?> Notes { get; init; }
}
