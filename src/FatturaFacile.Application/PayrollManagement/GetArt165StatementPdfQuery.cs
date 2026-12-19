// <copyright file="GetArt165StatementPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the PDF of the annual Art. 165 TUIR statement of a new frontier worker, in the language of the user.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Options">The year, the exchange rate and the other income.</param>
public sealed record GetArt165StatementPdfQuery(Guid EmployeeId, FrontierStatementOptions Options) : IQuery<LedgerExportFile>, IFrontierStatementRequest;
