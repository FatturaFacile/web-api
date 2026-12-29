// <copyright file="BillingOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The saved invoices or quotes of the current user.</summary>
/// <param name="NextNumber">The number suggested for a new document.</param>
/// <param name="Documents">The newest documents first.</param>
/// <param name="OpenTotals">What is still awaited per currency.</param>
/// <param name="Defaults">The sender and settings of the newest document, with the names of the draft; none without one.</param>
public sealed record BillingOverviewDto(string NextNumber, IReadOnlyList<BillingOverviewRowDto> Documents, IReadOnlyList<BillingOpenTotalDto> OpenTotals, JsonElement? Defaults);
