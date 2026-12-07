// <copyright file="ImportIso20022StatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Imports an ISO 20022 camt.053 or camt.054 file ("POST /api/v1/banking/iso20022/import", Laravel "ImportIso20022Request"): an
/// ".xml" file of at most 10 MB.
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The text of the file.</param>
/// <param name="AutoReconcile">The "auto_reconcile" flag as it was sent; the lines are reconciled unless it is false.</param>
public sealed record ImportIso20022StatementCommand(string? FileName, string? Content, string? AutoReconcile = null)
    : ICommand<Iso20022ImportDto>, ITransactionalRequest, IBankStatementUpload;
