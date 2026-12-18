// <copyright file="AnomalyPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The paging of the anomalies of a reconciliation.</summary>
/// <param name="CurrentPage">The page.</param>
/// <param name="PerPage">The size of a page.</param>
/// <param name="Total">The anomalies that match the filters.</param>
/// <param name="LastPage">The last page.</param>
public sealed record AnomalyPageDto(int CurrentPage, int PerPage, int Total, int LastPage);
