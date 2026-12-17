// <copyright file="UpdateEmergencyContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="UpdateEmergencyContactCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="access">The master data access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateEmergencyContactCommandHandler(IRepository<EmergencyContact> contacts, MasterDataAccess access, IUnitOfWork unitOfWork) : IRequestHandler<UpdateEmergencyContactCommand, EmergencyContactDto>
{
    /// <inheritdoc/>
    public Task<EmergencyContactDto> Handle(UpdateEmergencyContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmergencyContactDto> HandleCoreAsync(UpdateEmergencyContactCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(request.ContactId, cancellationToken).ConfigureAwait(false);
        if (contact is null || contact.EmployeeId != employee.Id)
        {
            throw HrErrors.EmergencyContactNotFound();
        }

        ContactChanges.Apply(contact, request, access);
        contacts.Update(contact);
        await access.AppendAsync("HR_EMERGENCY_CONTACT_UPDATED", nameof(EmergencyContact), contact.Id, employee.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return access.View(contact);
    }
}
