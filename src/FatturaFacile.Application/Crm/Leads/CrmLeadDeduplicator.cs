// <copyright file="CrmLeadDeduplicator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Finds the leads, contacts and accounts a submission may already belong to.</summary>
/// <param name="leads">The leads.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="candidates">The duplicate candidates.</param>
/// <param name="settings">The settings.</param>
/// <param name="executor">The query executor.</param>
public sealed class CrmLeadDeduplicator(
    IRepository<CrmLead> leads,
    IRepository<Contact> contacts,
    IRepository<CrmAccount> accounts,
    IRepository<CrmLeadDuplicateCandidate> candidates,
    CrmLeadSettingsStore settings,
    IQueryExecutor executor)
{
    private const int FuzzyScanLimit = 500;

    /// <summary>Finds the matches of a lead, excluding itself.</summary>
    /// <param name="lead">The lead with normalized identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matches, exact ones first.</returns>
    public Task<IReadOnlyList<CrmDuplicateMatch>> FindAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        return FindAsyncCoreAsync(lead, cancellationToken);
    }

    /// <summary>Records the matches of a lead as candidates to review.</summary>
    /// <param name="lead">The lead.</param>
    /// <param name="matches">The matches.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(CrmLead lead, IReadOnlyList<CrmDuplicateMatch> matches, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        ArgumentNullException.ThrowIfNull(matches);
        return RecordAsyncCoreAsync(lead, matches, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmDuplicateMatch>> FindAsyncCoreAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        var email = CrmLeadNormalizer.Email(lead.Email);
        var phone = lead.PhoneE164 ?? CrmLeadNormalizer.Phone(lead.Phone, lead.Country);
        var vats = CrmLeadNormalizer.VatVariants(lead.VatNumber).ToList();
        var company = CrmLeadNormalizer.Company(lead.CompanyName);
        var id = lead.Id;
        var active = leads.Query().Where(l => l.Id != id && l.MergedIntoLeadId == null && l.Status != CrmLeadStatuses.Converted);
        var matches = new List<CrmDuplicateMatch>();
        string[] emails = email is null ? [] : [email];
        string[] phones = phone is null ? [] : [phone];
        if (email is not null || phone is not null || vats.Count > 0)
        {
            var exact = await executor.ToListAsync(
                active.Where(l => emails.Contains(l.Email!) || phones.Contains(l.PhoneE164!) || vats.Contains(l.VatNumber!))
                    .OrderBy(l => l.CreatedAt)
                    .Take(50),
                cancellationToken).ConfigureAwait(false);
            foreach (var other in exact)
            {
                var fallback = email is not null && string.Equals(other.Email, email, StringComparison.Ordinal) ? "email" : "phone";
                var type = other.VatNumber is not null && vats.Contains(other.VatNumber) ? "vat" : fallback;
                matches.Add(new CrmDuplicateMatch("lead", other.Id, type, 1m));
            }
        }

        if (email is not null || vats.Count > 0)
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, RCS1155 // The comparison is translated to SQL.
            var known = await executor.ToListAsync(
                contacts.Query().Where(c => emails.Contains(c.Email!.ToLower()) || vats.Contains(c.VatNumber!)).Take(20),
                cancellationToken).ConfigureAwait(false);
#pragma warning restore CA1304, CA1311, CA1862, MA0011, RCS1155
            foreach (var contact in known)
            {
                var type = contact.VatNumber is not null && vats.Contains(contact.VatNumber) ? "vat" : "email";
                matches.Add(new CrmDuplicateMatch("contact", contact.Id, type, 1m));
                var contactId = (Guid?)contact.Id;
                var linked = await accounts.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false);
                matches.AddRange(linked.Select(a => new CrmDuplicateMatch("account", a.Id, type, 1m)));
            }
        }

        if (company is { Length: >= 4 })
        {
            var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
            var named = await executor.ToListAsync(
                active.Where(l => l.CompanyNormalized != null).OrderByDescending(l => l.CreatedAt).Take(FuzzyScanLimit),
                cancellationToken).ConfigureAwait(false);
            foreach (var other in named.Where(l => l.CompanyNormalized!.Length >= 4 && matches.TrueForAll(m => m.RecordId != l.Id)))
            {
                var (distance, similarity) = CrmLeadNormalizer.Compare(company, other.CompanyNormalized!);
                if (distance <= setting.DedupLevenshteinMax || similarity >= setting.DedupSimilarityMin)
                {
                    matches.Add(new CrmDuplicateMatch("lead", other.Id, "company_fuzzy", similarity));
                }
            }
        }

        return matches;
    }

    private async Task RecordAsyncCoreAsync(CrmLead lead, IReadOnlyList<CrmDuplicateMatch> matches, CancellationToken cancellationToken)
    {
        foreach (var match in matches)
        {
            await candidates.AddAsync(
                new CrmLeadDuplicateCandidate
                {
                    LeadId = lead.Id,
                    CandidateLeadId = string.Equals(match.RecordType, "lead", StringComparison.Ordinal) ? match.RecordId : null,
                    ContactId = string.Equals(match.RecordType, "contact", StringComparison.Ordinal) ? match.RecordId : null,
                    AccountId = string.Equals(match.RecordType, "account", StringComparison.Ordinal) ? match.RecordId : null,
                    MatchType = match.MatchType,
                    Confidence = match.Confidence,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
