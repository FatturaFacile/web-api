// <copyright file="FxTenantFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>What the module needs to know about the active company.</summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="Jurisdiction">The jurisdiction, from the country of the company.</param>
/// <param name="ReportingCurrency">The reporting currency, the default currency of the company.</param>
public sealed record FxTenantFacts(Guid TenantId, string Jurisdiction, string ReportingCurrency);
