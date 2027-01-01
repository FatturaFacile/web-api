// <copyright file="CrmDuplicatePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Builds duplicate candidates with their lead and the record it looks like.</summary>
/// <param name="leads">The leads.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="presenter">The lead presenter.</param>
public sealed class CrmDuplicatePresenter(
    IRepository<CrmLead> leads,
    IRepository<Contact> contacts,
    IRepository<CrmAccount> accounts,
    CrmLeadPresenter presenter)
{
    /// <summary>Presents candidates.</summary>
    /// <param name="candidates">The candidates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the same order.</returns>
    public Task<IReadOnlyList<CrmDuplicateCandidateDto>> PresentAsync(IReadOnlyList<CrmLeadDuplicateCandidate> candidates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        return PresentAsyncCoreAsync(candidates, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmDuplicateCandidateDto>> PresentAsyncCoreAsync(IReadOnlyList<CrmLeadDuplicateCandidate> candidates, CancellationToken cancellationToken)
    {
        var leadIds = candidates.Select(c => c.LeadId).Concat(candidates.Where(c => c.CandidateLeadId is not null).Select(c => c.CandidateLeadId!.Value)).Distinct().ToList();
        var contactIds = candidates.Where(c => c.ContactId is not null).Select(c => c.ContactId!.Value).Distinct().ToList();
        var accountIds = candidates.Where(c => c.AccountId is not null).Select(c => c.AccountId!.Value).Distinct().ToList();
        var found = await leads.ListAsync(l => leadIds.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        var answers = (await presenter.PresentAsync(found, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var people = await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var companies = await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return
        [
            .. candidates.Select(c => new CrmDuplicateCandidateDto
            {
                Id = c.Id,
                Lead = answers.GetValueOrDefault(c.LeadId),
                Candidate = Reference(c),
                MatchType = c.MatchType,
                Confidence = c.Confidence,
                Status = c.Status,
                ResolvedBy = c.ResolvedBy,
                ResolvedAt = c.ResolvedAt,
                CreatedAt = c.CreatedAt,
            }),
        ];

        CrmDuplicateRefDto? Reference(CrmLeadDuplicateCandidate candidate)
        {
            if (candidate.CandidateLeadId is { } leadId)
            {
                return new CrmDuplicateRefDto("lead", leadId, answers.GetValueOrDefault(leadId)?.FullName);
            }

            if (candidate.ContactId is { } contactId)
            {
                var contact = people.FirstOrDefault(p => p.Id == contactId);
                var label = contact is null ? null : string.Join(' ', new[] { contact.CompanyName ?? $"{contact.FirstName} {contact.LastName}".Trim(), contact.Email, contact.VatNumber }.Where(v => !string.IsNullOrEmpty(v)));
                return new CrmDuplicateRefDto("contact", contactId, label);
            }

            return candidate.AccountId is { } accountId
                ? new CrmDuplicateRefDto("account", accountId, companies.FirstOrDefault(a => a.Id == accountId)?.Name)
                : null;
        }
    }
}
