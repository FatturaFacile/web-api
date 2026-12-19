// <copyright file="GetArt165StatementPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetArt165StatementPdfQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="documents">The statement documents.</param>
/// <param name="clock">The clock.</param>
public sealed class GetArt165StatementPdfQueryHandler(PayrollEmployees employees, FrontierStatementDocuments documents, IDateTimeProvider clock)
    : IRequestHandler<GetArt165StatementPdfQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(GetArt165StatementPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(GetArt165StatementPdfQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await documents.PdfAsync(employee, request.Options.Year ?? clock.UtcNow.Year, request.Options, cancellationToken).ConfigureAwait(false);
    }
}
