// <copyright file="PartnerRepointResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>What was moved and what stayed, per table column.</summary>
/// <param name="Moved">The rows moved.</param>
/// <param name="Retained">The rows left (history, or a unique value the survivor already holds).</param>
public sealed record PartnerRepointResult(IReadOnlyList<PartnerReferenceCount> Moved, IReadOnlyList<PartnerReferenceCount> Retained);
