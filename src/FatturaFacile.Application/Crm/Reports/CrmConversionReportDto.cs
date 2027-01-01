// <copyright file="CrmConversionReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>How leads and deals convert.</summary>
/// <param name="Leads">The leads.</param>
/// <param name="Opportunities">The closed deals.</param>
public sealed record CrmConversionReportDto(CrmLeadConversionDto Leads, CrmDealConversionDto Opportunities);
