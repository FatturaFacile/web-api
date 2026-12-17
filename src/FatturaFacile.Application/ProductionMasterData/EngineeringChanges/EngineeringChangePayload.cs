// <copyright file="EngineeringChangePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>What an engineering change asks for.</summary>
/// <param name="NewRevision">The requested revision label.</param>
/// <param name="Components">The component changes.</param>
/// <param name="ProposalBomId">The revision prepared with the change.</param>
public sealed record EngineeringChangePayload(string? NewRevision, IReadOnlyList<EngineeringComponentChange> Components, Guid? ProposalBomId);
