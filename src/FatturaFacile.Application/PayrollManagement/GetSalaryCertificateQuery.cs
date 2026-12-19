// <copyright file="GetSalaryCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the data of the Swiss salary certificate with the box 15 annotations on the frontier regime, the teleworking days in Italy and the municipality of residence.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record GetSalaryCertificateQuery(Guid EmployeeId, FrontierFilter Filter) : IQuery<FrontierCertificateDto>, IFrontierFiltered;
