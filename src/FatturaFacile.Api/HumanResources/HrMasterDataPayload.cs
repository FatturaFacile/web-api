// <copyright file="HrMasterDataPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.MasterData;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the emergency contact and residence permit endpoints.</summary>
public static class HrMasterDataPayload
{
    /// <summary>Reads the body of <see cref="CreateEmergencyContactCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateEmergencyContactCommand> CreateContactAsync(Guid id, JsonElement body, IValidator<CreateEmergencyContactCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateEmergencyContactCommand
        {
            EmployeeId = id,
            Name = reader.ReadString(body, "name"),
            Relationship = reader.ReadString(body, "relationship"),
            Phone = reader.ReadString(body, "phone"),
            AlternatePhone = reader.ReadString(body, "alternate_phone"),
            Email = reader.ReadString(body, "email"),
            Priority = reader.ReadInt(body, "priority"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateEmergencyContactCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateEmergencyContactCommand> UpdateContactAsync(Guid id, Guid contactId, JsonElement body, IValidator<UpdateEmergencyContactCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateEmergencyContactCommand
        {
            EmployeeId = id,
            ContactId = contactId,
            Name = reader.ReadString(body, "name"),
            Relationship = reader.ReadString(body, "relationship"),
            Phone = reader.ReadString(body, "phone"),
            AlternatePhone = reader.ReadString(body, "alternate_phone"),
            Email = reader.ReadString(body, "email"),
            Priority = reader.ReadInt(body, "priority"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateResidencePermitCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateResidencePermitCommand> CreatePermitAsync(Guid id, JsonElement body, IValidator<CreateResidencePermitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateResidencePermitCommand
        {
            EmployeeId = id,
            PermitType = reader.ReadString(body, "permit_type"),
            PermitNumber = reader.ReadString(body, "permit_number"),
            IssuedOn = reader.ReadDateOnly(body, "issued_on"),
            ExpiresOn = reader.ReadDateOnly(body, "expires_on"),
            RenewalRequested = reader.ReadBoolean(body, "renewal_requested"),
            RenewalRequestedOn = reader.ReadDateOnly(body, "renewal_requested_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateResidencePermitCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="permitId">The permit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateResidencePermitCommand> UpdatePermitAsync(Guid id, Guid permitId, JsonElement body, IValidator<UpdateResidencePermitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateResidencePermitCommand
        {
            EmployeeId = id,
            PermitId = permitId,
            PermitType = reader.ReadString(body, "permit_type"),
            PermitNumber = reader.ReadString(body, "permit_number"),
            IssuedOn = reader.ReadDateOnly(body, "issued_on"),
            ExpiresOn = reader.ReadDateOnly(body, "expires_on"),
            RenewalRequested = reader.ReadBoolean(body, "renewal_requested"),
            RenewalRequestedOn = reader.ReadDateOnly(body, "renewal_requested_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
