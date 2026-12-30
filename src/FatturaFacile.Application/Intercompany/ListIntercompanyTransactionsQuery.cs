// <copyright file="ListIntercompanyTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the transactions of a group.
/// </summary>
/// <param name="GroupId">The group.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListIntercompanyTransactionsQuery(Guid GroupId, GridRequest Grid) : IRequest<IntercompanyTransactionPage>
{
    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the payment status filter.</summary>
    public string? PaymentStatus { get; init; }

    /// <summary>Gets the issuing entity filter.</summary>
    public Guid? SourceTenantId { get; init; }

    /// <summary>Gets the receiving entity filter.</summary>
    public Guid? MirrorTenantId { get; init; }
}
