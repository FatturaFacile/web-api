// <copyright file="ListSwissVatExportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="ListSwissVatExportsQuery"/>: the latest export first; a return that does not exist is a 404.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="exports">The export repository.</param>
public sealed class ListSwissVatExportsQueryHandler(IRepository<SwissVatReturn> returns, IRepository<SwissVatXmlExport> exports)
    : IRequestHandler<ListSwissVatExportsQuery, IReadOnlyList<SwissVatXmlExportDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatXmlExportDto>> Handle(ListSwissVatExportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SwissVatXmlExportDto>> HandleCoreAsync(ListSwissVatExportsQuery query, CancellationToken cancellationToken)
    {
        _ = await returns.GetByIdAsync(query.ReturnId, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        var rows = await exports.ListAsync(e => e.SwissVatReturnId == query.ReturnId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(static e => e.ExportedAt).Select(SwissVatXmlExportDto.From)];
    }
}
