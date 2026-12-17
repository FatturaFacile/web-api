// <copyright file="AddSalaryComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Handles <see cref="AddSalaryComponentCommand"/>.</summary>
/// <param name="components">The salary components.</param>
/// <param name="access">The contract access.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddSalaryComponentCommandHandler(IRepository<ContractSalaryComponent> components, ContractAccess access, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AddSalaryComponentCommand, SalaryComponentDto>
{
    /// <inheritdoc/>
    public Task<SalaryComponentDto> Handle(AddSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalaryComponentDto> HandleCoreAsync(AddSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        var contract = await access.ContractAsync(request.ContractId, cancellationToken).ConfigureAwait(false);
        if (!contract.IsActive)
        {
            throw HrErrors.ContractNotActive();
        }

        var component = new ContractSalaryComponent { ContractId = contract.Id, ValidFrom = contract.StartDate };
        ContractChanges.Apply(component, request);
        await components.AddAsync(component, cancellationToken).ConfigureAwait(false);
        await access.AppendAsync("HR_SALARY_COMPONENT_CREATED", nameof(ContractSalaryComponent), component.Id, contract.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SalaryComponentDto>(component);
    }
}
