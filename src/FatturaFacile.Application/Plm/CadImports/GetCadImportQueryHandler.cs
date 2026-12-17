// <copyright file="GetCadImportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Reads an import session.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="reader">The reader.</param>
public sealed class GetCadImportQueryHandler(IRepository<CadImportSession> sessions, CadImportReader reader)
    : IRequestHandler<GetCadImportQuery, CadImportDto>
{
    /// <inheritdoc/>
    public Task<CadImportDto> Handle(GetCadImportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CadImportDto> HandleCoreAsync(GetCadImportQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.CadImportNotFound();
        return await reader.DescribeAsync(session, cancellationToken).ConfigureAwait(false);
    }
}
