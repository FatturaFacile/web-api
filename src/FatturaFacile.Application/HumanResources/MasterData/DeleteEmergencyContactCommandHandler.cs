// <copyright file="DeleteEmergencyContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="DeleteEmergencyContactCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="access">The master data access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEmergencyContactCommandHandler(IRepository<EmergencyContact> contacts, MasterDataAccess access, IUnitOfWork unitOfWork) : IRequestHandler<DeleteEmergencyContactCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEmergencyContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteEmergencyContactCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(request.ContactId, cancellationToken).ConfigureAwait(false);
        if (contact is null || contact.EmployeeId != employee.Id)
        {
            throw HrErrors.EmergencyContactNotFound();
        }

        contacts.Remove(contact);
        await access.AppendAsync("HR_EMERGENCY_CONTACT_DELETED", nameof(EmergencyContact), contact.Id, employee.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
