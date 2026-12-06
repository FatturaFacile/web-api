// <copyright file="ExportSupplierPaymentFileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Purchases.PaymentFiles;

/// <summary>
/// Validates <see cref="ExportSupplierPaymentFileCommand"/> with the inline rules of Laravel
/// "PurchasesController::exportPain001".
/// </summary>
public sealed class ExportSupplierPaymentFileCommandValidator : AbstractValidator<ExportSupplierPaymentFileCommand>
{
    /// <summary>
    /// The file format of the SEPA credit transfers of Italy.
    /// </summary>
    public const string SepaFormat = "sepa_pain_001_it";

    /// <summary>
    /// The file format of the Swiss ISO 20022 credit transfers.
    /// </summary>
    public const string SwissFormat = "iso_pain_001_ch";

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportSupplierPaymentFileCommandValidator"/> class.
    /// </summary>
    public ExportSupplierPaymentFileCommandValidator()
    {
        _ = RuleFor(c => c.InvoiceIds)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The invoice ids field is required.")
            .Must(ids => ids!.Count > 0)
            .WithMessage("The invoice ids field must have at least 1 items.")
            .OverridePropertyName("invoice_ids");
        _ = RuleFor(c => c.Format)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The format field is required.")
            .Must(format => string.Equals(format, SepaFormat, StringComparison.Ordinal) || string.Equals(format, SwissFormat, StringComparison.Ordinal))
            .WithMessage("The selected format is invalid.");
    }
}
