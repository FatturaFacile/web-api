// <copyright file="GetIntercompanyReconciliationBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a batch with its items.
/// </summary>
/// <param name="Id">The batch.</param>
public sealed record GetIntercompanyReconciliationBatchQuery(Guid Id) : IRequest<IntercompanyReconciliationBatchDto>
{
    /// <summary>Gets the anomaly filter.</summary>
    public string? AnomalyType { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the issuing entity filter.</summary>
    public Guid? EntityATenantId { get; init; }

    /// <summary>Gets the receiving entity filter.</summary>
    public Guid? EntityBTenantId { get; init; }
}
