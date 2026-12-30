// <copyright file="ChildcareFamilyAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// Identifies the guardian behind a family token and limits what it reaches to its own children. The token binds the company.
/// </summary>
/// <param name="portalTokens">The portal token service.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="children">The children.</param>
public sealed class ChildcareFamilyAccess(
    PortalTokenService portalTokens,
    IRepository<Contact> contacts,
    IRepository<ChildcareReferencePerson> persons,
    IRepository<ChildcareChild> children)
{
    /// <summary>The token type of the family links.</summary>
    public const string TokenType = "childcare_family";

    /// <summary>Resolves the guardian of a token.</summary>
    /// <param name="token">The raw value of the X-Family-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact of the guardian.</returns>
    /// <exception cref="Exceptions.UnauthenticatedException">The token is missing, unknown, expired or revoked.</exception>
    public async Task<Contact> ResolveAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw ChildcareErrors.FamilyTokenRequired();
        }

        PortalAccessToken access;
        try
        {
            access = await portalTokens.ResolveTokenAsync(token, TokenType, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is EntityNotFoundException or GoneException)
        {
            throw ChildcareErrors.FamilyTokenInvalid();
        }

        return await contacts.GetByIdAsync(access.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.FamilyTokenInvalid();
    }

    /// <summary>Returns the children the contact is a guardian of.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The children, by reference code.</returns>
    public async Task<IReadOnlyList<ChildcareChild>> ChildrenAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var guardianOf = await persons.ListAsync(p => p.PortalContactId == contactId && p.IsGuardian, cancellationToken).ConfigureAwait(false);
        var ids = guardianOf.Select(p => p.ChildId).Distinct().ToList();
        var found = await children.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(c => c.ReferenceCode, StringComparer.Ordinal)];
    }

    /// <summary>Returns a child of the contact; any other child is not found, so a family never reaches another one.</summary>
    /// <param name="contactId">The contact of the guardian.</param>
    /// <param name="childId">The child.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The child of the guardian.</returns>
    /// <exception cref="EntityNotFoundException">The child is not one of the guardian.</exception>
    public async Task<ChildcareChild> ChildAsync(Guid contactId, Guid childId, CancellationToken cancellationToken)
    {
        var found = await ChildrenAsync(contactId, cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault(c => c.Id == childId) ?? throw ChildcareErrors.NotFound();
    }
}
