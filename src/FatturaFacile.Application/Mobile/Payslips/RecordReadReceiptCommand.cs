// <copyright file="RecordReadReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Records the read receipt of a document opened from a copy the app holds offline; only the first receipt is stored (Laravel
/// "MobilePayslipController@readReceipt").
/// </summary>
/// <param name="Id">The document.</param>
public sealed record RecordReadReceiptCommand(Guid Id) : ICommand<ReadReceiptDto>, ITransactionalRequest;
