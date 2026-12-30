// <copyright file="ProposeIntercompanyNettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Proposes the netting of two entities.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ProposeIntercompanyNettingCommand(Guid GroupId) : IRequest<IntercompanyNettingRunDto>
{
    /// <summary>Gets the first entity.</summary>
    public Guid? EntityATenantId { get; init; }

    /// <summary>Gets the second entity.</summary>
    public Guid? EntityBTenantId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly? AsOfDate { get; init; }

    /// <summary>Gets the netting currency; the one of the oldest open item when absent.</summary>
    public string? Currency { get; init; }
}
