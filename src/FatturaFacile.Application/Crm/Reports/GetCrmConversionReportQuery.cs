// <copyright file="GetCrmConversionReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Reports the conversion of leads created and deals closed in a period.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetCrmConversionReportQuery(DateOnly? From, DateOnly? To) : IQuery<CrmConversionReportDto>;
