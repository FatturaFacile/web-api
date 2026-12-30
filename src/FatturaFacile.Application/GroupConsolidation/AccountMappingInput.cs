// <copyright file="AccountMappingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A mapping as sent by the client.</summary>
/// <param name="NodeId">The entity, null for every entity.</param>
/// <param name="SourceAccountCode">The source account.</param>
/// <param name="GroupAccountCode">The group account.</param>
/// <param name="IcTag">The intercompany tag.</param>
/// <param name="CounterpartyNodeId">The counterparty entity.</param>
public sealed record AccountMappingInput(Guid? NodeId, string? SourceAccountCode, string? GroupAccountCode, string? IcTag, Guid? CounterpartyNodeId);
