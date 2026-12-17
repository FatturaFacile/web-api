// <copyright file="MrpActionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>The result of a proposal action.</summary>
public sealed record MrpActionResultDto
{
    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the proposals changed.</summary>
    public int Processed { get; init; }

    /// <summary>Gets the requisitions.</summary>
    public IReadOnlyList<Guid> PurchaseRequisitionIds { get; init; } = [];

    /// <summary>Gets the production orders.</summary>
    public IReadOnlyList<Guid> ProductionOrderIds { get; init; } = [];

    /// <summary>Gets the proposals.</summary>
    public IReadOnlyList<MrpProposalDto> Proposals { get; init; } = [];
}
