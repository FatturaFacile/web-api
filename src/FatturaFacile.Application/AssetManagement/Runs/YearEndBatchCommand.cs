// <copyright file="YearEndBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>
/// Runs the year-end depreciation of both books: the statutory run (posted to the general ledger unless asked not to) and the tax run
/// (Laravel "ExecuteYearEndBatchRequest").
/// </summary>
public sealed record YearEndBatchCommand : ICommand<YearEndBatchDto>, ITransactionalRequest
{
    /// <summary>Gets the year (1900 to 2200).</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets a value indicating whether the statutory charges are posted to the general ledger (the default).</summary>
    public Optional<bool?> AutoPostToGl { get; init; }
}
