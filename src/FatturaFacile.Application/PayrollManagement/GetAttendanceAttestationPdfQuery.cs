// <copyright file="GetAttendanceAttestationPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the PDF of the attendance and border return attestation, in the language of the user.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record GetAttendanceAttestationPdfQuery(Guid EmployeeId, FrontierFilter Filter) : IQuery<LedgerExportFile>, IFrontierFiltered;
