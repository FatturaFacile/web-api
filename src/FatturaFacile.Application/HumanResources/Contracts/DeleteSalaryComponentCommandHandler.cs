// <copyright file="DeleteSalaryComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Handles <see cref="DeleteSalaryComponentCommand"/>.</summary>
/// <param name="components">The salary components.</param>
/// <param name="access">The contract access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSalaryComponentCommandHandler(IRepository<ContractSalaryComponent> components, ContractAccess access, IUnitOfWork unitOfWork) : IRequestHandler<DeleteSalaryComponentCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        var component = await access.ChangeableComponentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        components.Remove(component);
        await access.AppendAsync("HR_SALARY_COMPONENT_DELETED", nameof(ContractSalaryComponent), component.Id, component.ContractId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
