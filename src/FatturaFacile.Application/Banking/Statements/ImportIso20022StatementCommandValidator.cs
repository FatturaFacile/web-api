// <copyright file="ImportIso20022StatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="ImportIso20022StatementCommand"/>: an ".xml" file of at most 10 MB.
/// </summary>
public sealed class ImportIso20022StatementCommandValidator : BankStatementUploadValidator<ImportIso20022StatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImportIso20022StatementCommandValidator"/> class.
    /// </summary>
    public ImportIso20022StatementCommandValidator()
        : base(".xml")
    {
    }
}
