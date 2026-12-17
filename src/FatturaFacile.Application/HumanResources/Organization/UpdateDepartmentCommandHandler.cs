// <copyright file="UpdateDepartmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="UpdateDepartmentCommand"/>.</summary>
/// <param name="departments">The departments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateDepartmentCommandHandler(IRepository<Department> departments, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateDepartmentCommand, DepartmentDto>
{
    /// <inheritdoc/>
    public Task<DepartmentDto> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Department department, DepartmentFields fields)
    {
        department.Code = fields.Code.Or(fallback: null)?.Trim() ?? department.Code;
        department.Name = fields.Name.Or(fallback: null)?.Trim() ?? department.Name;
        department.ParentId = fields.ParentId.Or(department.ParentId);
        department.BusinessUnitId = fields.BusinessUnitId.Or(department.BusinessUnitId);
        department.CostCenterId = fields.CostCenterId.Or(department.CostCenterId);
        department.ManagerEmployeeId = fields.ManagerEmployeeId.Or(department.ManagerEmployeeId);
        department.IsActive = fields.IsActive.Or(fallback: null) ?? department.IsActive;
    }

    private async Task EnsureNoCycleAsync(Guid id, Guid parent, CancellationToken cancellationToken)
    {
        var parents = (await departments.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.ParentId);
        var seen = new HashSet<Guid>();
        for (Guid? ancestor = parent; ancestor is { } current && seen.Add(current); ancestor = parents.GetValueOrDefault(current))
        {
            if (current == id)
            {
                throw HrErrors.DepartmentCycle();
            }
        }
    }

    private async Task<DepartmentDto> HandleCoreAsync(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await departments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.DepartmentNotFound();
        if (request.ParentId.Or(fallback: null) is { } parent)
        {
            await EnsureNoCycleAsync(department.Id, parent, cancellationToken).ConfigureAwait(false);
        }

        Apply(department, request);
        var code = department.Code;
        if (await departments.AnyAsync(x => x.Code == code && x.Id != request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.DepartmentCodeExists();
        }

        departments.Update(department);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DepartmentDto>(department);
    }
}
