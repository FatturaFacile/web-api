// <copyright file="GetDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="GetDossierQuery"/>.</summary>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class GetDossierQueryHandler(DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork) : IRequestHandler<GetDossierQuery, EmployeeDossierDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDossierDto> Handle(GetDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDossierDto> HandleCoreAsync(GetDossierQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await recorder.ReadAsync(employee.Id.ToString("D"), "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await access.ViewAsync([employee], cancellationToken).ConfigureAwait(false))[0];
    }
}
