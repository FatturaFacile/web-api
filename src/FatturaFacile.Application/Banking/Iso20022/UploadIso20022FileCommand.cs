// <copyright file="UploadIso20022FileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Uploads any ISO 20022 file ("POST /api/v1/banking/iso20022/upload", Laravel "UploadIso20022Request"): a camt.053 or camt.054
/// statement is imported, a pain.002 status report is summarised and a pain.001 file is refused.
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The text of the file.</param>
/// <param name="AutoReconcile">The "auto_reconcile" flag as it was sent; the lines are reconciled unless it is false.</param>
/// <param name="PaymentBatchId">The "payment_batch_id" as it was sent (the treasury payment batches are not ported, so no id is accepted).</param>
public sealed record UploadIso20022FileCommand(string? FileName, string? Content, string? AutoReconcile = null, string? PaymentBatchId = null)
    : ICommand<Iso20022UploadDto>, ITransactionalRequest, IBankStatementUpload;
