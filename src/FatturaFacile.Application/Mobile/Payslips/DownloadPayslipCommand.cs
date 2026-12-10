// <copyright file="DownloadPayslipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Reads the PDF of an own published document and records the read receipt on the first opening (Laravel
/// "MobilePayslipController@download").
/// </summary>
/// <param name="Id">The document.</param>
public sealed record DownloadPayslipCommand(Guid Id) : ICommand<PayslipFile>, ITransactionalRequest;
