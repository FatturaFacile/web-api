// <copyright file="CrmAutomationSubjects.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Names and addresses of the contacts and leads of enrolments.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="leads">The leads.</param>
public sealed class CrmAutomationSubjects(IRepository<Contact> contacts, IRepository<CrmLead> leads)
{
    /// <summary>Gets the e-mail address of a contact or lead.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="leadId">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The address, or null.</returns>
    public async Task<string?> EmailAsync(Guid? contactId, Guid? leadId, CancellationToken cancellationToken)
    {
        if (contactId is { } contact)
        {
            var found = await contacts.GetByIdAsync(contact, cancellationToken).ConfigureAwait(false);
            return found?.Email;
        }

        return leadId is { } lead ? (await leads.GetByIdAsync(lead, cancellationToken).ConfigureAwait(false))?.Email : null;
    }

    /// <summary>Presents enrolments with the names of their subjects.</summary>
    /// <param name="enrollments">The enrolments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers.</returns>
    public Task<IReadOnlyList<CrmAutomationEnrollmentDto>> PresentAsync(IReadOnlyList<CrmAutomationEnrollment> enrollments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(enrollments);
        return PresentCoreAsync(enrollments, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmAutomationEnrollmentDto>> PresentCoreAsync(IReadOnlyList<CrmAutomationEnrollment> enrollments, CancellationToken cancellationToken)
    {
        var contactIds = enrollments.Where(e => e.ContactId is not null).Select(e => e.ContactId!.Value).ToList();
        var leadIds = enrollments.Where(e => e.LeadId is not null).Select(e => e.LeadId!.Value).ToList();
        var names = new Dictionary<Guid, string?>();
        foreach (var contact in await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
        {
            names[contact.Id] = contact.DisplayName;
        }

        foreach (var lead in await leads.ListAsync(l => leadIds.Contains(l.Id), cancellationToken).ConfigureAwait(false))
        {
            names[lead.Id] = string.IsNullOrWhiteSpace(lead.CompanyName) ? $"{lead.FirstName} {lead.LastName}".Trim() : lead.CompanyName;
        }

        return [.. enrollments.Select(e => CrmAutomationEnrollmentDto.From(e, names.GetValueOrDefault(e.ContactId ?? e.LeadId ?? Guid.Empty)))];
    }
}
