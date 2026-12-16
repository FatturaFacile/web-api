// <copyright file="JobPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>A posting of the analytical ledger as far as the profit and loss of a job needs it.</summary>
/// <param name="NatureType">The nature.</param>
/// <param name="SourceType">The source.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record JobPosting(string NatureType, string SourceType, decimal Amount, decimal Quantity);
