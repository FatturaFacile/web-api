// <copyright file="GetPayrollCertificatePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Downloads a salary certificate as a PDF.</summary>
/// <param name="Id">The certificate.</param>
public sealed record GetPayrollCertificatePdfQuery(Guid Id) : IQuery<LedgerExportFile>;
