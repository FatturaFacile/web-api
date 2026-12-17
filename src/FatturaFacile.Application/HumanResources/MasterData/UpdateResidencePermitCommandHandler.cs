// <copyright file="UpdateResidencePermitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="UpdateResidencePermitCommand"/>.</summary>
/// <param name="permits">The permits.</param>
/// <param name="access">The master data access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateResidencePermitCommandHandler(IRepository<ResidencePermit> permits, MasterDataAccess access, IUnitOfWork unitOfWork) : IRequestHandler<UpdateResidencePermitCommand, ResidencePermitDto>
{
    /// <inheritdoc/>
    public Task<ResidencePermitDto> Handle(UpdateResidencePermitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ResidencePermitDto> HandleCoreAsync(UpdateResidencePermitCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var permit = await permits.GetByIdAsync(request.PermitId, cancellationToken).ConfigureAwait(false);
        if (permit is null || permit.EmployeeId != employee.Id)
        {
            throw HrErrors.ResidencePermitNotFound();
        }

        ContactChanges.Apply(permit, request, access);
        permits.Update(permit);
        await access.AppendAsync("HR_RESIDENCE_PERMIT_UPDATED", nameof(ResidencePermit), permit.Id, employee.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return access.View(permit);
    }
}
