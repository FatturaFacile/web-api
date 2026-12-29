// <copyright file="ChildcareChildWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// Writes the values of a child, encrypting the personal and health data, and keeps a group within its capacity. Raising
/// the version of the group makes one of two concurrent admissions to the last place fail. Callers save the unit of work.
/// </summary>
/// <param name="children">The children.</param>
/// <param name="groups">The groups.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="protector">The field protection.</param>
public sealed class ChildcareChildWriter(
    IRepository<ChildcareChild> children,
    IRepository<ChildcareGroup> groups,
    IRepository<Contact> contacts,
    ISecretProtector protector)
{
    /// <summary>Requires a free place in a group.</summary>
    /// <param name="groupId">The group, if any.</param>
    /// <param name="childId">The child taking the place.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The group does not exist.</exception>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The group is full.</exception>
    public async Task RequirePlaceAsync(Guid? groupId, Guid childId, CancellationToken cancellationToken)
    {
        if (groupId is not { } id)
        {
            return;
        }

        var group = await groups.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.UnknownReference("group_id");
        if (group.Capacity <= 0)
        {
            return;
        }

        var active = await children
            .CountAsync(c => c.GroupId == id && c.Status == ChildcareChildStatuses.Active && c.Id != childId, cancellationToken)
            .ConfigureAwait(false);
        if (active >= group.Capacity)
        {
            throw ChildcareErrors.RuleViolation("childcare.group_full", "The group is full.");
        }

        groups.Update(group);
    }

    /// <summary>Sets the fields sent on a child, after checking the records they point to.</summary>
    /// <param name="child">The child.</param>
    /// <param name="fields">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(ChildcareChild child, ChildcareChildFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(child);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(child, fields, cancellationToken);
    }

    private static void ApplyEnrolment(ChildcareChild child, ChildcareChildFields fields)
    {
        child.GroupId = fields.GroupId.Or(child.GroupId);
        child.SubsidyCanton = fields.SubsidyCanton.Or(child.SubsidyCanton);
        child.EnrolledOn = fields.EnrolledOn.Or(fallback: null) ?? child.EnrolledOn;
        child.LeftOn = fields.LeftOn.Or(child.LeftOn);
        child.Status = fields.Status.Or(fallback: null) ?? child.Status;
    }

    private string? Seal(string? value) => value is null ? null : protector.Protect(value);

    private async Task ApplyCoreAsync(ChildcareChild child, ChildcareChildFields fields, CancellationToken cancellationToken)
    {
        if (fields.GroupId is { HasValue: true, Value: { } groupId }
            && !await groups.AnyAsync(g => g.Id == groupId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("group_id");
        }

        if (fields.BillingContactId is { HasValue: true, Value: { } contactId })
        {
            if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
            {
                throw ChildcareErrors.UnknownReference("billing_contact_id");
            }

            child.BillingContactId = contactId;
        }

        ApplyIdentity(child, fields);
        ApplyHealth(child, fields);
        ApplyEnrolment(child, fields);
    }

    private void ApplyIdentity(ChildcareChild child, ChildcareChildFields fields)
    {
        if (fields.FirstName is { HasValue: true, Value: { } first })
        {
            child.FirstNameProtected = protector.Protect(first);
        }

        if (fields.LastName is { HasValue: true, Value: { } last })
        {
            child.LastNameProtected = protector.Protect(last);
        }

        if (fields.BirthDate.HasValue)
        {
            child.BirthDateProtected = Seal(fields.BirthDate.Value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }
    }

    private void ApplyHealth(ChildcareChild child, ChildcareChildFields fields)
    {
        if (fields.Allergies.HasValue)
        {
            child.AllergiesProtected = Seal(fields.Allergies.Value);
        }

        if (fields.DietaryNotes.HasValue)
        {
            child.DietaryNotesProtected = Seal(fields.DietaryNotes.Value);
        }

        if (fields.HealthNotes.HasValue)
        {
            child.HealthNotesProtected = Seal(fields.HealthNotes.Value);
        }

        if (fields.SubsidyInputs.HasValue)
        {
            child.SubsidyInputsProtected = fields.SubsidyInputs.Value is { } inputs ? protector.Protect(JsonSerializer.Serialize(inputs)) : null;
        }
    }
}
