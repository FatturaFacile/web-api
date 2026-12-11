// <copyright file="CreateContractPartyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Validates <see cref="CreateContractPartyCommand"/>: a contact, supplier or user must belong to the company; an external person
/// has a name and no identifier.
/// </summary>
public sealed class CreateContractPartyCommandValidator : AbstractValidator<CreateContractPartyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractPartyCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="suppliers">The suppliers.</param>
    /// <param name="memberships">The memberships of the companies.</param>
    /// <param name="tenants">The active company.</param>
    public CreateContractPartyCommandValidator(
        IRepository<Contact> contacts,
        IRepository<Supplier> suppliers,
        IRepository<TenantMembership> memberships,
        ITenantProvider tenants)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(memberships);
        ArgumentNullException.ThrowIfNull(tenants);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "party_type", command.PartyType, Presence.Required, ContractPartyTypes.All);
            var external = string.Equals(command.PartyType.Value, ContractPartyTypes.External, StringComparison.Ordinal);
            if (external)
            {
                if (command.PartyId.Value is not null)
                {
                    ContractRules.Add(failures, "party_id", "The party id field is prohibited.");
                }
            }
            else
            {
                _ = ContractRules.Filled(failures, "party_id", command.PartyId, Presence.Required);
            }

            ContractRules.Text(failures, "name", command.Name, external ? Presence.Required : Presence.Optional, ContractParty.TextMaxLength);
            ContractRules.OneOf(failures, "role", command.Role, Presence.Required, ContractPartyRoles.All);
            ContractRules.Text(failures, "email", command.Email, Presence.Optional, ContractParty.TextMaxLength);
            if (command.Email.Value is { Length: > 0 } email && !EmailAddress.TryCreate(email, out _))
            {
                ContractRules.Add(failures, "email", "The email field must be a valid email address.");
            }

            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, ContractParty.NotesMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.PartyId.Value is not { } id)
            {
                return;
            }

            var tenantId = tenants.TenantId;
            var found = command.PartyType.Value switch
            {
                ContractPartyTypes.Contact => await contacts.AnyAsync(c => c.Id == id && c.TenantId == tenantId, cancellationToken).ConfigureAwait(false),
                ContractPartyTypes.Supplier => await suppliers.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false),
                ContractPartyTypes.User => await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == id, cancellationToken).ConfigureAwait(false),
                _ => true,
            };
            if (!found)
            {
                ContractRules.Add(failures, "party_id", "The selected party id is invalid.");
            }
        });
    }
}
