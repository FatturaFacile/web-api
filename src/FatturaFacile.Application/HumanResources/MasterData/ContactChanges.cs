// <copyright file="ContactChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Copies the sent fields to a stored record.</summary>
public static class ContactChanges
{
    /// <summary>Applies the sent fields of a contact.</summary>
    /// <param name="contact">The contact.</param>
    /// <param name="fields">The sent fields.</param>
    /// <param name="access">The access that protects the numbers.</param>
    public static void Apply(EmergencyContact contact, EmergencyContactFields fields, MasterDataAccess access)
    {
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(access);
        contact.Name = fields.Name.Or(contact.Name)!;
        contact.Relationship = fields.Relationship.Or(contact.Relationship);
        if (fields.Phone.HasValue)
        {
            contact.Phone = access.Protect(fields.Phone.Value)!;
        }

        if (fields.AlternatePhone.HasValue)
        {
            contact.AlternatePhone = access.Protect(fields.AlternatePhone.Value);
        }

        contact.Email = fields.Email.Or(contact.Email);
        contact.Priority = fields.Priority.Or(contact.Priority) ?? contact.Priority;
        contact.Notes = fields.Notes.Or(contact.Notes);
    }

    /// <summary>Applies the sent fields of a permit.</summary>
    /// <param name="permit">The permit.</param>
    /// <param name="fields">The sent fields.</param>
    /// <param name="access">The access that protects the number.</param>
    public static void Apply(ResidencePermit permit, ResidencePermitFields fields, MasterDataAccess access)
    {
        ArgumentNullException.ThrowIfNull(permit);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(access);
        permit.PermitType = fields.PermitType.Or(permit.PermitType)!;
        if (fields.PermitNumber.HasValue)
        {
            permit.PermitNumber = access.Protect(fields.PermitNumber.Value);
        }

        permit.IssuedOn = fields.IssuedOn.Or(permit.IssuedOn);
        permit.ExpiresOn = fields.ExpiresOn.Or(permit.ExpiresOn);
        permit.RenewalRequested = fields.RenewalRequested.Or(permit.RenewalRequested) ?? permit.RenewalRequested;
        permit.RenewalRequestedOn = fields.RenewalRequestedOn.Or(permit.RenewalRequestedOn);
        permit.Notes = fields.Notes.Or(permit.Notes);
    }
}
