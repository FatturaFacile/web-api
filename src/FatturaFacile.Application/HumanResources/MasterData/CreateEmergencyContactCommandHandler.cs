// <copyright file="CreateEmergencyContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="CreateEmergencyContactCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="access">The master data access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateEmergencyContactCommandHandler(IRepository<EmergencyContact> contacts, MasterDataAccess access, IUnitOfWork unitOfWork) : IRequestHandler<CreateEmergencyContactCommand, EmergencyContactDto>
{
    /// <inheritdoc/>
    public Task<EmergencyContactDto> Handle(CreateEmergencyContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmergencyContactDto> HandleCoreAsync(CreateEmergencyContactCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var employeeId = employee.Id;
        var existing = await contacts.ListAsync(x => x.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false);
        var contact = new EmergencyContact { EmployeeId = employeeId, Priority = existing.Select(x => x.Priority).DefaultIfEmpty(0).Max() + 1 };
        ContactChanges.Apply(contact, request, access);
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        await access.AppendAsync("HR_EMERGENCY_CONTACT_CREATED", nameof(EmergencyContact), contact.Id, employeeId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return access.View(contact);
    }
}
