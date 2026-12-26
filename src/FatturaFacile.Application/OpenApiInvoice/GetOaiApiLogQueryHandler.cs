// <copyright file="GetOaiApiLogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiApiLogQuery"/>.</summary>
/// <param name="logs">The call log.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiApiLogQueryHandler(IRepository<OaiApiLog> logs, OaiStore store, IMapper mapper) : IRequestHandler<GetOaiApiLogQuery, OaiApiLogDto>
{
    /// <inheritdoc/>
    public Task<OaiApiLogDto> Handle(GetOaiApiLogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiApiLogDto> HandleCoreAsync(GetOaiApiLogQuery request, CancellationToken cancellationToken)
    {
        var row = await logs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == store.CompanyId
            ? mapper.Map<OaiApiLogDto>(row)
            : throw OaiErrors.LogNotFound();
    }
}
