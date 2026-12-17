// <copyright file="CreateResidencePermitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="CreateResidencePermitCommand"/>.</summary>
/// <param name="permits">The permits.</param>
/// <param name="access">The master data access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateResidencePermitCommandHandler(IRepository<ResidencePermit> permits, MasterDataAccess access, IUnitOfWork unitOfWork) : IRequestHandler<CreateResidencePermitCommand, ResidencePermitDto>
{
    /// <inheritdoc/>
    public Task<ResidencePermitDto> Handle(CreateResidencePermitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ResidencePermitDto> HandleCoreAsync(CreateResidencePermitCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        if (employee.IsEuEeaChCitizen == true)
        {
            throw HrErrors.PermitNotForEuCitizen();
        }

        var permit = new ResidencePermit { EmployeeId = employee.Id };
        ContactChanges.Apply(permit, request, access);
        await permits.AddAsync(permit, cancellationToken).ConfigureAwait(false);
        await access.AppendAsync("HR_RESIDENCE_PERMIT_CREATED", nameof(ResidencePermit), permit.Id, employee.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return access.View(permit);
    }
}
