// <copyright file="UnavailableCustomerStatementExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;

namespace FatturaFacile.Infrastructure.Receivables;

/// <summary>
/// The default statement exporter: no PDF or spreadsheet renderer is configured, so both exports answer 503.
/// </summary>
public sealed class UnavailableCustomerStatementExporter : ICustomerStatementExporter
{
    /// <summary>
    /// The error code reported while no renderer is configured.
    /// </summary>
    public const string UnavailableCode = "statement_export_unavailable";

    /// <inheritdoc />
    public Task<StatementFile> PdfAsync(CustomerStatementDto statement, CancellationToken cancellationToken) => Unavailable();

    /// <inheritdoc />
    public Task<StatementFile> XlsxAsync(CustomerStatementDto statement, CancellationToken cancellationToken) => Unavailable();

    private static Task<StatementFile> Unavailable() =>
        Task.FromException<StatementFile>(new ServiceUnavailableException(UnavailableCode, "No renderer is configured to export customer statements."));
}
