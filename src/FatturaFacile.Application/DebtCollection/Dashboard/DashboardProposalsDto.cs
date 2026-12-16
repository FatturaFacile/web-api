// <copyright file="DashboardProposalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>What the dunning proposal would send now.</summary>
/// <param name="Total">The number of items due for a notice.</param>
/// <param name="ByLevel">The number of items per dunning level, keyed "0" to "3".</param>
public sealed record DashboardProposalsDto(int Total, IReadOnlyDictionary<string, int> ByLevel);
