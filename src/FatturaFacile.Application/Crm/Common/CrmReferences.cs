// <copyright file="CrmReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Common;

/// <summary>Checks that the records a request refers to belong to the active tenant, and identifies the actor.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="leads">The leads.</param>
/// <param name="opportunities">The opportunities.</param>
public sealed class CrmReferences(
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IRepository<TenantMembership> memberships,
    IRepository<Contact> contacts,
    IRepository<CrmAccount> accounts,
    IRepository<CrmLead> leads,
    IRepository<CrmOpportunity> opportunities)
{
    /// <summary>Gets the signed-in user.</summary>
    public Guid? ActorId => currentUser.UserId;

    /// <summary>Gets the active tenant.</summary>
    /// <exception cref="InvalidOperationException">The request is not valid.</exception>
    public Guid TenantId => tenants.TenantId ?? throw new InvalidOperationException("No active tenant.");

    /// <summary>The failure of a reference to a record that does not exist in the tenant.</summary>
    /// <param name="field">The request field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Unknown(string field) =>
        new("crm_unknown_reference", field, "The selected record does not exist.");

    /// <summary>Fails when a user is not a member of the tenant.</summary>
    /// <param name="userId">The user, if any.</param>
    /// <param name="field">The request field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public async Task EnsureMemberAsync(Guid? userId, string field, CancellationToken cancellationToken)
    {
        var tenantId = TenantId;
        if (userId is { } id && id != ActorId
            && !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == id, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown(field);
        }
    }

    /// <summary>Tells whether an account is linked to a contact.</summary>
    /// <param name="accountId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when it is.</returns>
    public Task<bool> AccountHasContactAsync(Guid accountId, CancellationToken cancellationToken) =>
        accounts.AnyAsync(a => a.Id == accountId && a.ContactId != null, cancellationToken);

    /// <summary>Fails when a contact does not exist.</summary>
    /// <param name="id">The contact, if any.</param>
    /// <param name="field">The request field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public async Task EnsureContactAsync(Guid? id, string field, CancellationToken cancellationToken)
    {
        if (id is { } key && !await contacts.AnyAsync(c => c.Id == key, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown(field);
        }
    }

    /// <summary>Fails when an account does not exist.</summary>
    /// <param name="id">The account, if any.</param>
    /// <param name="field">The request field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public async Task EnsureAccountAsync(Guid? id, string field, CancellationToken cancellationToken)
    {
        if (id is { } key && !await accounts.AnyAsync(a => a.Id == key, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown(field);
        }
    }

    /// <summary>Fails when a lead does not exist.</summary>
    /// <param name="id">The lead, if any.</param>
    /// <param name="field">The request field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public async Task EnsureLeadAsync(Guid? id, string field, CancellationToken cancellationToken)
    {
        if (id is { } key && !await leads.AnyAsync(l => l.Id == key, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown(field);
        }
    }

    /// <summary>Fails when the record an activity refers to does not exist.</summary>
    /// <param name="type">The record type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public async Task EnsureRelatedAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        var exists = type switch
        {
            CrmRelatedTypes.Lead => await leads.AnyAsync(l => l.Id == id, cancellationToken).ConfigureAwait(false),
            CrmRelatedTypes.Account => await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false),
            CrmRelatedTypes.Contact => await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false),
            CrmRelatedTypes.Opportunity => await opportunities.AnyAsync(o => o.Id == id, cancellationToken).ConfigureAwait(false),
            _ => false,
        };
        if (!exists)
        {
            throw Unknown("related_id");
        }
    }
}
