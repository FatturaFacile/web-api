// <copyright file="PublishPayslipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// HR: uploads a PDF to the document drawer of an employee and notifies them by push (Laravel
/// "MobilePayslipController@store").
/// </summary>
/// <param name="UserId">The employee.</param>
/// <param name="DocumentType">The kind of the document: payslip, cu or lohnausweis.</param>
/// <param name="PeriodYear">The year of the period.</param>
/// <param name="PeriodMonth">The month of the period, empty for the annual documents.</param>
/// <param name="Title">The title.</param>
/// <param name="Country">The country of the document: IT or CH.</param>
/// <param name="FileLength">The size of the uploaded file in bytes, when a file was sent.</param>
/// <param name="File">The content of the uploaded file; empty when the file was too large to be read.</param>
public sealed record PublishPayslipCommand(
    Guid? UserId,
    string? DocumentType,
    int? PeriodYear,
    int? PeriodMonth,
    string? Title,
    string? Country,
    long? FileLength,
    ReadOnlyMemory<byte>? File) : ICommand<PayslipDocumentDto>, ITransactionalRequest;
