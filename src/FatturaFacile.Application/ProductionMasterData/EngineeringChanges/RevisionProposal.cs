// <copyright file="RevisionProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>A revision proposed together with its engineering change.</summary>
/// <param name="Reason">The reason.</param>
/// <param name="Title">The title.</param>
/// <param name="NewRevision">The revision label.</param>
/// <param name="EffectiveFrom">The first day of validity.</param>
/// <param name="Changes">The component changes.</param>
public sealed record RevisionProposal(string Reason, string? Title, string? NewRevision, DateOnly? EffectiveFrom, IReadOnlyList<BomComponentInput> Changes);
