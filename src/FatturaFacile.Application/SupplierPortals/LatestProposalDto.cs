// <copyright file="LatestProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The newest change proposal of an order.</summary>
/// <param name="Id">The proposal.</param>
/// <param name="Status">The status.</param>
/// <param name="DecisionReason">The reason of the buyer.</param>
/// <param name="DecidedAt">When it was decided.</param>
public sealed record LatestProposalDto(Guid Id, string Status, string? DecisionReason, DateTime? DecidedAt);
