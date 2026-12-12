// <copyright file="LoadUnitStatusCount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// The load units of one status.
/// </summary>
/// <param name="Status">The status.</param>
/// <param name="Total">The units.</param>
public sealed record LoadUnitStatusCount(string Status, int Total);
