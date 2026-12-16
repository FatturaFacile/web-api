// <copyright file="LeaseListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>The filters of the lease list.</summary>
/// <param name="Status">The status.</param>
/// <param name="AssetClass">The asset class.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Exemption">The exemption.</param>
/// <param name="Search">Part of the number, title or lessor.</param>
public sealed record LeaseListFilter(string? Status, string? AssetClass, string? Currency, string? Exemption, string? Search);
