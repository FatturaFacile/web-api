// <copyright file="GetSalaryCertificatePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the PDF of the salary certificate with the box 15 annotations, in the language of the user.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record GetSalaryCertificatePdfQuery(Guid EmployeeId, FrontierFilter Filter) : IQuery<LedgerExportFile>, IFrontierFiltered;
