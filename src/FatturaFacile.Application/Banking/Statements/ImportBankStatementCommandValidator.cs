// <copyright file="ImportBankStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="ImportBankStatementCommand"/>: an ".cbi", ".txt" or ".xml" file of at most 10 MB.
/// </summary>
public sealed class ImportBankStatementCommandValidator : BankStatementUploadValidator<ImportBankStatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImportBankStatementCommandValidator"/> class.
    /// </summary>
    public ImportBankStatementCommandValidator()
        : base(".cbi", ".txt", ".xml")
    {
    }
}
