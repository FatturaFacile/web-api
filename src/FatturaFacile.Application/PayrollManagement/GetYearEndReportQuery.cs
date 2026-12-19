// <copyright file="GetYearEndReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Summarizes the closed payroll runs of a year per employee.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="Version">The version of the layout (5.0 or 6.0), the default one when none.</param>
public sealed record GetYearEndReportQuery(int? Year, string? Version) : IQuery<PayrollYearEndDto>, IPayrollYearRequest;
