// <copyright file="UpdateDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="UpdateDossierCommand"/>.</summary>
/// <param name="employees">The employees dependency.</param>
/// <param name="writer">The writer dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class UpdateDossierCommandHandler(IRepository<Employee> employees, DossierWriter writer, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork) : IRequestHandler<UpdateDossierCommand, EmployeeDossierDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDossierDto> Handle(UpdateDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDossierDto> HandleCoreAsync(UpdateDossierCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var previous = access.Snapshot(employee);
        await writer.ApplyAsync(employee, request, cancellationToken).ConfigureAwait(false);
        employees.Update(employee);
        var entry = new DossierHistoryEntry
        {
            EmployeeId = employee.Id,
            ChangeType = "regime_change",
            EffectiveDate = access.Today,
            PreviousSnapshot = previous,
            NewSnapshot = access.Snapshot(employee),
            Reason = request.Reason.Or(fallback: null) ?? "Dossier update",
        };
        await recorder.RecordAsync(entry, "HR_DOSSIER_UPDATED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await access.ViewAsync([employee], cancellationToken).ConfigureAwait(false))[0];
    }
}
