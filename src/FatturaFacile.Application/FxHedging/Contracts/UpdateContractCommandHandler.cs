// <copyright file="UpdateContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Handles <see cref="UpdateContractCommand"/>.</summary>
/// <param name="writer">The contract writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateContractCommandHandler(ContractWriter writer, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateContractCommand, ContractDto>
{
    /// <inheritdoc/>
    public Task<ContractDto> Handle(UpdateContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDto> HandleCoreAsync(UpdateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await writer.UpdateAsync(request.Id, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContractDto>(contract);
    }
}
