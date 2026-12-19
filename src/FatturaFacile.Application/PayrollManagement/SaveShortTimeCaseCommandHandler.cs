// <copyright file="SaveShortTimeCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveShortTimeCaseCommand"/>.</summary>
/// <param name="cases">The cases.</param>
/// <param name="departments">The departments.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveShortTimeCaseCommandHandler(IRepository<PayrollShortTimeCase> cases, IRepository<Department> departments, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SaveShortTimeCaseCommand, PayrollShortTimeCaseDto>
{
    /// <inheritdoc/>
    public Task<PayrollShortTimeCaseDto> Handle(SaveShortTimeCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollShortTimeCaseDto> HandleCoreAsync(SaveShortTimeCaseCommand request, CancellationToken cancellationToken)
    {
        if (request.DepartmentId.Value is { } departmentId && await departments.GetByIdAsync(departmentId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw PayrollErrors.DepartmentReferenceInvalid();
        }

        var row = new PayrollShortTimeCase
        {
            Kind = request.Kind.Value!,
            DepartmentId = request.DepartmentId.Value,
            Cause = request.Cause.Value!,
            NotifiedOn = request.NotifiedOn.Value,
            IsUrgent = request.IsUrgent.Value ?? false,
            StartsOn = request.StartsOn.Value!.Value,
            EndsOn = request.EndsOn.Value,
            AuthorityReference = request.AuthorityReference.Value,
        };
        row.AssignTenant(tenant.TenantId);
        await cases.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PayrollShortTimeCaseDto>(row);
    }
}
