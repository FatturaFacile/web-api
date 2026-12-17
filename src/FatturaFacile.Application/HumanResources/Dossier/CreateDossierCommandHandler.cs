// <copyright file="CreateDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="CreateDossierCommand"/>.</summary>
/// <param name="employees">The employees dependency.</param>
/// <param name="writer">The writer dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class CreateDossierCommandHandler(IRepository<Employee> employees, DossierWriter writer, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork) : IRequestHandler<CreateDossierCommand, EmployeeDossierDto>
{
    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <inheritdoc/>
    public Task<EmployeeDossierDto> Handle(CreateDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDossierDto> HandleCoreAsync(CreateDossierCommand request, CancellationToken cancellationToken)
    {
        var employee = new Employee { HireDate = access.Today };
        await writer.ApplyAsync(employee, request, cancellationToken).ConfigureAwait(false);
        if (employee.EmployeeNumber.Length == 0)
        {
            employee.EmployeeNumber = string.Create(CultureInfo.InvariantCulture, $"EMP-{access.Today:yyyyMMdd}-{RandomNumberGenerator.GetString(NumberAlphabet, 5)}");
        }

        await employees.AddAsync(employee, cancellationToken).ConfigureAwait(false);
        var entry = new DossierHistoryEntry
        {
            EmployeeId = employee.Id,
            ChangeType = "hire",
            EffectiveDate = access.Today,
            NewSnapshot = access.Snapshot(employee),
            Reason = request.Reason.Or(fallback: null) ?? "Dossier created",
        };
        await recorder.RecordAsync(entry, "HR_DOSSIER_CREATED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await access.ViewAsync([employee], cancellationToken).ConfigureAwait(false))[0];
    }
}
