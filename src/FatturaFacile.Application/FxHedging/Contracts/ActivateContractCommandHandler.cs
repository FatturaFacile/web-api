// <copyright file="ActivateContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Handles <see cref="ActivateContractCommand"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ActivateContractCommandHandler(IRepository<FxDerivativeContract> contracts, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ActivateContractCommand, ContractDto>
{
    /// <inheritdoc/>
    public Task<ContractDto> Handle(ActivateContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDto> HandleCoreAsync(ActivateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        if (!string.Equals(contract.Status, FxContractStatuses.Draft, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.ContractNotDraft(contract.Status);
        }

        var speculative = string.Equals(contract.HedgePurpose, FxHedgePurposes.SpeculativeNonHedge, StringComparison.Ordinal);
        if (!speculative && string.IsNullOrWhiteSpace(contract.HedgedItemDescription))
        {
            throw FxHedgingErrors.HedgeDocumentationRequired();
        }

        contract.Status = FxContractStatuses.Active;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ContractDto>(contract);
    }
}
