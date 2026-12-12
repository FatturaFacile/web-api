// <copyright file="ImportStatementFileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Imports a bank statement file: camt.053, camt.054, CBI text or CSV. A CSV needs either a saved profile or an inline mapping.
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The text of the file.</param>
/// <param name="AutoReconcile">The "auto_reconcile" flag, as it was sent.</param>
/// <param name="Format">The format of the file: auto, camt053, camt054, cbi or csv.</param>
/// <param name="CsvProfileId">The saved CSV profile, as it was sent.</param>
/// <param name="Csv">The inline CSV mapping.</param>
public sealed record ImportStatementFileCommand(
    string? FileName,
    string? Content,
    string? AutoReconcile,
    string? Format,
    string? CsvProfileId,
    CsvStatementInput? Csv)
    : ICommand<StatementImportDto>, ITransactionalRequest, IBankStatementUpload;
