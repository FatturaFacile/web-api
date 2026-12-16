// <copyright file="ExpireContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Handles <see cref="ExpireContractCommand"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExpireContractCommandHandler(IRepository<FxDerivativeContract> contracts, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ExpireContractCommand, ContractDto>
{
    private static readonly string[] Open = [FxContractStatuses.Active, FxContractStatuses.PartiallyAllocated];

    /// <inheritdoc/>
    public Task<ContractDto> Handle(ExpireContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDto> HandleCoreAsync(ExpireContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        if (!Open.Contains(contract.Status, StringComparer.Ordinal) || contract.MaturityDate >= today)
        {
            throw FxHedgingErrors.ContractNotExpirable(contract.Status);
        }

        contract.Status = FxContractStatuses.Expired;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContractDto>(contract);
    }
}
