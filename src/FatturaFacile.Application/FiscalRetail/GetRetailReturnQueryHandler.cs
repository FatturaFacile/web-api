// <copyright file="GetRetailReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads a return.</summary>
/// <param name="returns">The returns.</param>
/// <param name="lines">The returned lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRetailReturnQueryHandler(
    IRepository<RetailReturn> returns,
    IRepository<RetailReturnLine> lines,
    IMapper mapper) : IRequestHandler<GetRetailReturnQuery, RetailReturnDto>
{
    /// <inheritdoc/>
    public Task<RetailReturnDto> Handle(GetRetailReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailReturnDto> HandleCoreAsync(GetRetailReturnQuery request, CancellationToken cancellationToken)
    {
        var record = await returns.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RetailReturn), request.Id);
        var rows = await lines.ListAsync(l => l.RetailReturnId == record.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RetailReturnDto>(record) with { Lines = [.. rows.OrderBy(l => l.Id).Select(mapper.Map<RetailReturnLineDto>)] };
    }
}
