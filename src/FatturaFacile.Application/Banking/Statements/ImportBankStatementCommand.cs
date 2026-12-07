// <copyright file="ImportBankStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Imports a bank statement file ("POST /api/v1/banking/statements/import", Laravel "ImportBankStatementRequest"): a camt.053 or
/// camt.054 file (".xml" or ".txt") or a CBI file (".cbi"), at most 10 MB.
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The text of the file.</param>
/// <param name="AutoReconcile">The "auto_reconcile" flag as it was sent; the lines are reconciled unless it is false.</param>
public sealed record ImportBankStatementCommand(string? FileName, string? Content, string? AutoReconcile = null)
    : ICommand<BankStatementDto>, ITransactionalRequest, IBankStatementUpload;
