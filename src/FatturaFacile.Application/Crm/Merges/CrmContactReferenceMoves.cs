// <copyright file="CrmContactReferenceMoves.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>What happened to the references of a merged contact.</summary>
/// <param name="Repointed">The records moved, by table and column.</param>
/// <param name="Retained">The records that still refer to the merged contact (evidence kept on purpose, rows outside the companies of the user), by table and column.</param>
public sealed record CrmContactReferenceMoves(IReadOnlyDictionary<string, int> Repointed, IReadOnlyDictionary<string, int> Retained);
