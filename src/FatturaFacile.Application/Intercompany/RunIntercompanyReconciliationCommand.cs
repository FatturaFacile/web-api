// <copyright file="RunIntercompanyReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Creates a reconciliation batch.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record RunIntercompanyReconciliationCommand(Guid GroupId) : IRequest<IntercompanyReconciliationBatchDto>
{
    /// <summary>Gets the date of the balances.</summary>
    public DateOnly? AsOfDate { get; init; }

    /// <summary>Gets whether the documents are compared; yes when absent.</summary>
    public bool? AutoMatch { get; init; }
}
