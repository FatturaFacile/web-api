// <copyright file="IBankStatementUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// A statement file uploaded to be imported (Laravel "ImportBankStatementRequest" and "ImportIso20022Request").
/// </summary>
public interface IBankStatementUpload
{
    /// <summary>
    /// Gets the name of the uploaded file.
    /// </summary>
    public string? FileName { get; }

    /// <summary>
    /// Gets the text of the file (at most 10 MB), or <see langword="null"/> when no file was sent.
    /// </summary>
    public string? Content { get; }

    /// <summary>
    /// Gets the "auto_reconcile" flag as it was sent.
    /// </summary>
    public string? AutoReconcile { get; }
}
