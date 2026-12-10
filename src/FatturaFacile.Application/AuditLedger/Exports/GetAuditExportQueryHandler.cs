// <copyright file="GetAuditExportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AuditLedger.Common;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Handles <see cref="GetAuditExportQuery"/>.
/// </summary>
/// <param name="finder">The finder of exports.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAuditExportQueryHandler(AuditExportFinder finder, IMapper mapper) : IRequestHandler<GetAuditExportQuery, AuditExportDto>
{
    /// <inheritdoc/>
    public Task<AuditExportDto> Handle(GetAuditExportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditExportDto> HandleCoreAsync(GetAuditExportQuery request, CancellationToken cancellationToken)
    {
        var export = await finder.FindAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AuditLedgerErrors.Export(request.Id);
        return mapper.Map<AuditExportDto>(export);
    }
}
