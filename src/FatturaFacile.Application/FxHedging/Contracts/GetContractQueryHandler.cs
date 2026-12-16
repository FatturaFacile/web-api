// <copyright file="GetContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Handles <see cref="GetContractQuery"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetContractQueryHandler(IRepository<FxDerivativeContract> contracts, IMapper mapper) : IRequestHandler<GetContractQuery, ContractDto>
{
    /// <inheritdoc/>
    public Task<ContractDto> Handle(GetContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDto> HandleCoreAsync(GetContractQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        return mapper.Map<ContractDto>(contract);
    }
}
