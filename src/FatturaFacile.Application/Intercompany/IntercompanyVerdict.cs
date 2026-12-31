// <copyright file="IntercompanyVerdict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The outcome of the comparison of a pair.
/// </summary>
/// <param name="Anomaly">The anomaly type.</param>
/// <param name="Reason">The reason code.</param>
/// <param name="Difference">The difference in the document currency.</param>
/// <param name="DifferenceGroupCurrency">The difference in the group currency.</param>
public sealed record IntercompanyVerdict(string Anomaly, string? Reason, decimal Difference, decimal DifferenceGroupCurrency);
