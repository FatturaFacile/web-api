// <copyright file="GetTaxCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the data of the annual tax certificate (Certificazione Unica) of the employees from the final payslips.</summary>
/// <param name="Year">The year.</param>
/// <param name="Version">The version of the layout, 6.0 when none.</param>
public sealed record GetTaxCertificateQuery(int? Year, string? Version) : IQuery<PayrollFilingDto>, IPayrollYearRequest;
