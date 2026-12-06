// <copyright file="GetDsarRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="GetDsarRequestQuery"/>.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetDsarRequestQueryHandler(IRepository<DsarRequest> requests, DsarRequestAssembler assembler)
    : IRequestHandler<GetDsarRequestQuery, DsarRequestDto>
{
    /// <inheritdoc/>
    public Task<DsarRequestDto> Handle(GetDsarRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DsarRequestDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var dsar = await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DsarRequest), id);
        return assembler.Assemble(dsar);
    }
}
