// <copyright file="AssociationAreaTokenService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Resolves X-Area-Token headers into an <see cref="AreaAccessContext"/> and enforces tenant maintenance mode on writes.
/// </summary>
/// <param name="portalTokens">The shared portal token service.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="guardianships">The guardianship repository.</param>
/// <param name="instructorCourses">The instructor course lookup.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The time provider.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AssociationAreaTokenService(
    PortalTokenService portalTokens,
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts,
    IRepository<AssociationMember> members,
    IRepository<AssociationGuardianship> guardianships,
    AssociationInstructorCourseLookup instructorCourses,
    ISecretProtector protector,
    TimeProvider timeProvider)
{
    /// <summary>The dedicated token type for the association member area.</summary>
    public const string TokenType = "association_area";

    /// <summary>
    /// Resolves and validates the member-area token and builds the caller's <see cref="AreaAccessContext"/>.
    /// </summary>
    /// <param name="areaToken">The raw X-Area-Token header value.</param>
    /// <param name="isUnsafeMethod">Whether the HTTP request is an unsafe write method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved <see cref="AreaAccessContext"/>.</returns>
    public Task<AreaAccessContext> ResolveAccessAsync(
        string? areaToken,
        bool isUnsafeMethod = false,
        CancellationToken cancellationToken = default) =>
        ResolveAccessCoreAsync(areaToken, isUnsafeMethod, cancellationToken);

    private async Task<AreaAccessContext> ResolveAccessCoreAsync(
        string? areaToken,
        bool isUnsafeMethod,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(areaToken))
        {
            throw AssociationErrors.AreaTokenRequired();
        }

        var accessToken = await portalTokens.ResolveTokenAsync(areaToken, TokenType, cancellationToken).ConfigureAwait(false);
        var tenantId = accessToken.TenantId ?? throw AssociationErrors.AreaTokenRequired();
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.AreaTokenRequired();

        if (isUnsafeMethod && tenant.IsMaintenance)
        {
            throw AssociationErrors.MaintenanceMode();
        }

        var contact = await contacts.GetByIdAsync(accessToken.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Contact not found.");

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var selfList = await members.ListAsync(m => m.ContactId == contact.Id, cancellationToken).ConfigureAwait(false);
        var selfRaw = selfList.Count > 0 ? selfList[0] : null;
        var self = selfRaw?.IsMinor(protector, today) == false ? selfRaw : null;

        var activeGuardianships = await guardianships.ListAsync(
            g => g.GuardianContactId == contact.Id
                && (g.ValidFrom == null || g.ValidFrom <= today),
            cancellationToken).ConfigureAwait(false);

        var wardIds = activeGuardianships
            .Where(g => g.ValidTo is null || g.ValidTo >= today)
            .Select(g => g.MinorMemberId)
            .Distinct()
            .ToHashSet();

        var wardsRaw = wardIds.Count == 0
            ? []
            : await members.ListAsync(m => wardIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var wards = wardsRaw.Where(w => w.IsMinor(protector, today)).ToList();

        Dictionary<Guid, Contact> wardContacts = [];
        if (wards.Count > 0)
        {
            var wardContactIds = wards.Select(w => w.ContactId).Distinct().ToHashSet();
            var loadedContacts = await contacts.ListAsync(c => wardContactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
            var contactMap = loadedContacts.ToDictionary(c => c.Id);
            foreach (var ward in wards)
            {
                if (contactMap.TryGetValue(ward.ContactId, out var wardContact))
                {
                    wardContacts[ward.Id] = wardContact;
                }
            }
        }

        var taughtCourses = self is null
            ? []
            : await instructorCourses.GetCoursesForInstructorAsync(self.Id, today, cancellationToken).ConfigureAwait(false);

        return new AreaAccessContext(accessToken, contact, self, wards, taughtCourses, wardContacts);
    }
}
