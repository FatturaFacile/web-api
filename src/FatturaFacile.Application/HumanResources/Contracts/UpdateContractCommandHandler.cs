// <copyright file="UpdateContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Handles <see cref="UpdateContractCommand"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="access">The contract access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateContractCommandHandler(IRepository<EmploymentContract> contracts, ContractAccess access, IUnitOfWork unitOfWork) : IRequestHandler<UpdateContractCommand, EmploymentContractDto>
{
    /// <inheritdoc/>
    public Task<EmploymentContractDto> Handle(UpdateContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmploymentContractDto> HandleCoreAsync(UpdateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await access.ContractAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!contract.IsActive)
        {
            throw HrErrors.ContractNotActive();
        }

        var failures = new List<ValidationFailure>();
        ContractValidation.NotBefore(failures, "end_date", request.EndDate.Or(fallback: null), contract.StartDate, "start date");
        ContractValidation.NotBefore(failures, "probation_end_date", request.ProbationEndDate.Or(fallback: null), contract.StartDate, "start date");
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        ContractChanges.Apply(contract, request);
        contracts.Update(contract);
        await access.AppendAsync("HR_CONTRACT_UPDATED", nameof(EmploymentContract), contract.Id, contract.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await access.ViewAsync([contract], cancellationToken).ConfigureAwait(false))[0];
    }
}
