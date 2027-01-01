// <copyright file="CrmSourceConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The conversion of the leads of a source.</summary>
/// <param name="LeadSource">The name of the source.</param>
/// <param name="Leads">The leads.</param>
/// <param name="Converted">The converted leads.</param>
/// <param name="ConversionRate">The converted share in percent.</param>
public sealed record CrmSourceConversionDto(string? LeadSource, int Leads, int Converted, decimal ConversionRate);
