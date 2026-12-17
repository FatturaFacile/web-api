// <copyright file="GetPermitProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Handles <see cref="GetPermitProfileQuery"/>.</summary>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="views">The views dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class GetPermitProfileQueryHandler(IRepository<WorkPermitProfile> profiles, DossierAccess access, DossierRecorder recorder, PermitProfileViews views, IUnitOfWork unitOfWork) : IRequestHandler<GetPermitProfileQuery, PermitProfileDto?>
{
    /// <inheritdoc/>
    public Task<PermitProfileDto?> Handle(GetPermitProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PermitProfileDto?> HandleCoreAsync(GetPermitProfileQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = employee.Id;
        var found = await profiles.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        await recorder.ReadAsync(id.ToString("D"), "permit_viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await views.ViewAsync(employee, found[0], cancellationToken).ConfigureAwait(false);
    }
}
