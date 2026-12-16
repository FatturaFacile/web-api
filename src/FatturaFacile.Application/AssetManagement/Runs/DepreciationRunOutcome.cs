// <copyright file="DepreciationRunOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>A depreciation run that was prepared, with the journal entries its charges were posted to.</summary>
/// <param name="Run">The run; it is added to the unit of work but not saved.</param>
/// <param name="JournalEntryIds">The journal entries of the statutory charges.</param>
public sealed record DepreciationRunOutcome(DepreciationRun Run, IReadOnlyList<Guid> JournalEntryIds);
