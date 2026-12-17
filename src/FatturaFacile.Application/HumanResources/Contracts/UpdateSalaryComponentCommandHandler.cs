// <copyright file="UpdateSalaryComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Handles <see cref="UpdateSalaryComponentCommand"/>.</summary>
/// <param name="components">The salary components.</param>
/// <param name="access">The contract access.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateSalaryComponentCommandHandler(IRepository<ContractSalaryComponent> components, ContractAccess access, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateSalaryComponentCommand, SalaryComponentDto>
{
    /// <inheritdoc/>
    public Task<SalaryComponentDto> Handle(UpdateSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalaryComponentDto> HandleCoreAsync(UpdateSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        var component = await access.ChangeableComponentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        ContractChanges.Apply(component, request);
        var failures = new List<ValidationFailure>();
        ContractValidation.NotBefore(failures, "valid_to", component.ValidTo, component.ValidFrom, "valid from");
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        components.Update(component);
        await access.AppendAsync("HR_SALARY_COMPONENT_UPDATED", nameof(ContractSalaryComponent), component.Id, component.ContractId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SalaryComponentDto>(component);
    }
}
