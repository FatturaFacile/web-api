// <copyright file="CreateDepartmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="CreateDepartmentCommand"/>.</summary>
/// <param name="departments">The departments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateDepartmentCommandHandler(IRepository<Department> departments, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateDepartmentCommand, DepartmentDto>
{
    /// <inheritdoc/>
    public Task<DepartmentDto> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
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

    private async Task<DepartmentDto> HandleCoreAsync(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = new Department();
        Apply(department, request);
        var code = department.Code;
        if (await departments.AnyAsync(x => x.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.DepartmentCodeExists();
        }

        await departments.AddAsync(department, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DepartmentDto>(department);
    }
}
