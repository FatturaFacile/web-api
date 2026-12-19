// <copyright file="ScanReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ScanReceiptCommand"/>.</summary>
public sealed class ScanReceiptCommandValidator : AbstractValidator<ScanReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ScanReceiptCommandValidator"/> class.</summary>
    public ScanReceiptCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.File is null)
            {
                context.AddFailure("file", "The file field is required.");
            }
            else if (command.File.Content.Length > ExpenseReceiptRules.MaxKilobytes * 1024)
            {
                context.AddFailure("file", "The file field must not be greater than 10240 kilobytes.");
            }
            else if (ExpenseReceiptRules.ContentTypeOf(command.File) is null)
            {
                context.AddFailure("file", "The file field must be a file of type: jpg, jpeg, png, webp, heic, pdf, txt.");
            }

            if (command.OcrText is { Length: > ExpenseReceiptRules.MaxOcrTextLength })
            {
                context.AddFailure("ocr_text", "The ocr text field must not be greater than 20000 characters.");
            }

            if (command.ExpenseReportId == Guid.Empty)
            {
                context.AddFailure("expense_report_id", "The expense report id field must be a valid UUID.");
            }
        });
    }
}
