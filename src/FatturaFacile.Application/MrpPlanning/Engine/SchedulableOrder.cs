// <copyright file="SchedulableOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A planned production order to place.</summary>
/// <param name="ProposalId">The proposal.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="NeedBy">The need date.</param>
/// <param name="Operations">The operations.</param>
public sealed record SchedulableOrder(
    Guid ProposalId,
    decimal Quantity,
    DateOnly NeedBy,
    IReadOnlyList<RoutingStep> Operations);
