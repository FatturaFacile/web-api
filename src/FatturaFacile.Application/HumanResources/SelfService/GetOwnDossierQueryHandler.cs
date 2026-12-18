// <copyright file="GetOwnDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="GetOwnDossierQuery"/>.</summary>
/// <param name="own">The own record.</param>
/// <param name="access">The dossier access.</param>
/// <param name="recorder">The access recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetOwnDossierQueryHandler(OwnEmployee own, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork) : IRequestHandler<GetOwnDossierQuery, EmployeeDossierDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDossierDto> Handle(GetOwnDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<EmployeeDossierDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        await recorder.ReadAsync(employee.Id.ToString("D"), "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await access.ViewAsync([employee], cancellationToken).ConfigureAwait(false))[0];
    }
}
