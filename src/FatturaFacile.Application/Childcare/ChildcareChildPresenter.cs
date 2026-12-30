// <copyright file="ChildcareChildPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>Decrypts children and adds the names of their group and billing contact.</summary>
/// <param name="groups">The groups.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="protector">The field protection.</param>
public sealed class ChildcareChildPresenter(IRepository<ChildcareGroup> groups, IRepository<Contact> contacts, ISecretProtector protector)
{
    /// <summary>Presents children in the order given.</summary>
    /// <param name="children">The children.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<ChildcareChildDto>> PresentAsync(IReadOnlyList<ChildcareChild> children, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(children);
        return PresentCoreAsync(children, cancellationToken);
    }

    /// <summary>Presents one child.</summary>
    /// <param name="child">The child.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    public Task<ChildcareChildDto> PresentAsync(ChildcareChild child, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(child);
        return PresentOneAsync(child, cancellationToken);
    }

    /// <summary>Decrypts a reference person.</summary>
    /// <param name="person">The person.</param>
    /// <returns>The record.</returns>
    public ChildcareReferencePersonDto Present(ChildcareReferencePerson person)
    {
        ArgumentNullException.ThrowIfNull(person);
        return new ChildcareReferencePersonDto(
            person.Id,
            person.ChildId,
            protector.Unprotect(person.FullNameProtected),
            Open(person.PhoneProtected),
            Open(person.EmailProtected),
            person.Relationship,
            person.IsGuardian,
            person.CanPickUp,
            person.PortalContactId,
            person.CreatedAt,
            person.UpdatedAt);
    }

    private string? Open(string? value) => value is null ? null : protector.Unprotect(value);

    private ChildcareChildDto Map(ChildcareChild child, Dictionary<Guid, string> groupNames, Dictionary<Guid, string> contactNames) =>
        new(
            child.Id,
            child.ReferenceCode,
            child.GroupId,
            child.GroupId is { } group ? groupNames.GetValueOrDefault(group) : null,
            child.BillingContactId,
            contactNames.GetValueOrDefault(child.BillingContactId),
            protector.Unprotect(child.FirstNameProtected),
            protector.Unprotect(child.LastNameProtected),
            Open(child.BirthDateProtected) is { } birth ? DateOnly.ParseExact(birth, "yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
            Open(child.AllergiesProtected),
            Open(child.DietaryNotesProtected),
            Open(child.HealthNotesProtected),
            Open(child.SubsidyInputsProtected) is { } inputs ? JsonSerializer.Deserialize<Dictionary<string, decimal>>(inputs) : null,
            child.SubsidyCanton,
            child.EnrolledOn,
            child.LeftOn,
            child.Status,
            child.CreatedAt,
            child.UpdatedAt,
            Position: null,
            ReferencePersons: null,
            WeeklyPlans: null);

    private async Task<ChildcareChildDto> PresentOneAsync(ChildcareChild child, CancellationToken cancellationToken)
    {
        var records = await PresentCoreAsync([child], cancellationToken).ConfigureAwait(false);
        return records[0];
    }

    private async Task<IReadOnlyList<ChildcareChildDto>> PresentCoreAsync(IReadOnlyList<ChildcareChild> children, CancellationToken cancellationToken)
    {
        var groupIds = children.Where(c => c.GroupId is not null).Select(c => c.GroupId!.Value).Distinct().ToList();
        var contactIds = children.Select(c => c.BillingContactId).Distinct().ToList();
        var groupNames = (await groups.ListAsync(g => groupIds.Contains(g.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(g => g.Id, g => g.Name);
        var contactNames = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        return [.. children.Select(c => Map(c, groupNames, contactNames))];
    }
}
