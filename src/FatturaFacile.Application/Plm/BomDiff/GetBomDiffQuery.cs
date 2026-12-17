// <copyright file="GetBomDiffQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>
/// Compares two bills of materials (given directly or through two revisions), or the engineering list of one revision with
/// its manufacturing bill.
/// </summary>
/// <param name="FromRevisionId">The older revision.</param>
/// <param name="ToRevisionId">The newer revision.</param>
/// <param name="FromBomId">The older bill.</param>
/// <param name="ToBomId">The newer bill.</param>
/// <param name="RevisionId">The revision whose engineering list is compared with its bill.</param>
public sealed record GetBomDiffQuery(string? FromRevisionId, string? ToRevisionId, string? FromBomId, string? ToBomId, string? RevisionId) : IQuery<BomDiffDto>;
