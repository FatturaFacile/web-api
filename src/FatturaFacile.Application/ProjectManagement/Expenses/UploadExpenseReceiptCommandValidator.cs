// <copyright file="UploadExpenseReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Validates <see cref="UploadExpenseReceiptCommand"/>.</summary>
public sealed class UploadExpenseReceiptCommandValidator : AbstractValidator<UploadExpenseReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadExpenseReceiptCommandValidator"/> class.</summary>
    public UploadExpenseReceiptCommandValidator()
    {
        this.Check((command, failures) => ExpenseRules.Receipt(failures, command.File));
    }
}
