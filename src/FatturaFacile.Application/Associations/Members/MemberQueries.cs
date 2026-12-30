// <copyright file="MemberQueries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The people of the registry matching a filter, shared by the list and the export.</summary>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="assignments">The registry types held.</param>
/// <param name="offices">The offices held.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class MemberQueries(
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationRegistryAssignment> assignments,
    IRepository<AssociationMemberSocialRole> offices,
    IRepository<AssociationMembership> memberships,
    TimeProvider timeProvider)
{
    /// <summary>Applies the filter.</summary>
    /// <param name="filter">The filter.</param>
    /// <returns>The query.</returns>
    public IQueryable<AssociationMember> Filtered(MemberFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var source = members.Query();
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            source = source.Where(m => m.Status == filter.Status);
        }

        if (filter.RegistryTypeId is { } typeId)
        {
            var held = assignments.Query().Where(a => a.RegistryTypeId == typeId && a.ValidFrom <= today && (a.ValidTo == null || a.ValidTo >= today));
            source = source.Where(m => held.Any(a => a.MemberId == m.Id));
        }

        if (filter.SocialRoleId is { } roleId)
        {
            var held = offices.Query().Where(o => o.SocialRoleId == roleId && (o.ValidTo == null || o.ValidTo >= today));
            source = source.Where(m => held.Any(o => o.MemberId == m.Id));
        }

        if (filter.YearId is { } yearId)
        {
            var year = memberships.Query().Where(x => x.YearId == yearId);
            source = source.Where(m => year.Any(x => x.MemberId == m.Id));
        }

        if (!string.IsNullOrWhiteSpace(filter.MembershipStatus))
        {
            var inStatus = memberships.Query().Where(x => x.Status == filter.MembershipStatus);
            source = source.Where(m => inStatus.Any(x => x.MemberId == m.Id));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var found = Matching(filter.Search);
            source = source.Where(m => found.Any(c => c.Id == m.ContactId));
        }

        return source.OrderBy(m => m.Id);
    }

    private IQueryable<Contact> Matching(string search)
    {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1067, S1449 // Translated to SQL LOWER by the provider.
        var term = search.Trim().ToLower();
        return contacts.Query().Where(c =>
            (c.FirstName != null && c.FirstName.ToLower().Contains(term))
            || (c.LastName != null && c.LastName.ToLower().Contains(term))
            || (c.Email != null && c.Email.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1067, S1449
    }
}
