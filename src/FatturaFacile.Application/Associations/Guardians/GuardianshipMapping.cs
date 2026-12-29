// <copyright file="GuardianshipMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Shapes a guardian link.</summary>
public static class GuardianshipMapping
{
    /// <summary>Shapes a link with the contact of the guardian.</summary>
    /// <param name="link">The link.</param>
    /// <param name="contact">The contact, when found.</param>
    /// <returns>The shaped record.</returns>
    public static GuardianshipDto ToDto(AssociationGuardianship link, Contact? contact)
    {
        ArgumentNullException.ThrowIfNull(link);
        return new GuardianshipDto(
            link.Id,
            link.MinorMemberId,
            link.GuardianContactId,
            link.Relationship,
            link.IsPrimary,
            link.ValidFrom,
            link.ValidTo,
            contact is null ? null : new GuardianContactDto(contact.Id, contact.FirstName, contact.LastName, contact.Email, contact.Phone));
    }
}
