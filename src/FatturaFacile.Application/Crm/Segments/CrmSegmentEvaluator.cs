// <copyright file="CrmSegmentEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Turns a saved segment (whitelisted conditions) into the contacts or leads that match it now.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="leads">The leads.</param>
/// <param name="consents">The consents.</param>
public sealed class CrmSegmentEvaluator(IRepository<Contact> contacts, IRepository<CrmLead> leads, CrmConsentService consents)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private static readonly string[] Operators = ["eq", "neq", "contains", "starts_with", "in", "gte", "lte", "is_null", "not_null"];

    private static readonly Dictionary<string, Func<Contact, object?>> ContactFields = new(StringComparer.Ordinal)
    {
        ["type"] = c => c.Type,
        ["country"] = c => c.Country,
        ["company_name"] = c => c.CompanyName,
        ["first_name"] = c => c.FirstName,
        ["last_name"] = c => c.LastName,
        ["email"] = c => c.Email,
        ["phone"] = c => c.Phone,
        ["vat_number"] = c => c.VatNumber,
        ["fiscal_code"] = c => c.FiscalCode,
        ["document_language"] = c => c.DocumentLanguage,
        ["created_at"] = c => c.CreatedAt,
    };

    private static readonly Dictionary<string, Func<CrmLead, object?>> LeadFields = new(StringComparer.Ordinal)
    {
        ["status"] = l => l.Status,
        ["rating"] = l => l.Rating,
        ["score"] = l => l.Score,
        ["country"] = l => l.Country,
        ["company_name"] = l => l.CompanyName,
        ["title"] = l => l.Title,
        ["email"] = l => l.Email,
        ["phone"] = l => l.Phone,
        ["estimated_budget"] = l => l.EstimatedBudget,
        ["campaign_id"] = l => l.CampaignId,
        ["assigned_user_id"] = l => l.AssignedUserId,
        ["created_at"] = l => l.CreatedAt,
    };

    /// <summary>Reads the conditions of a segment and refuses the ones that cannot be evaluated.</summary>
    /// <param name="entity">Contacts or leads.</param>
    /// <param name="json">The stored conditions.</param>
    /// <returns>The conditions.</returns>
    /// <exception cref="FieldRuleViolationException">A condition is not supported.</exception>
    public static IReadOnlyList<SegmentFilter> Read(string entity, string? json)
    {
        List<SegmentFilter?>? filters;
        try
        {
            filters = JsonSerializer.Deserialize<List<SegmentFilter?>>(string.IsNullOrWhiteSpace(json) ? "[]" : json, Options);
        }
        catch (JsonException)
        {
            throw Invalid();
        }

        var leadSegment = string.Equals(entity, CrmSegmentEntities.Leads, StringComparison.Ordinal);
        return filters?.TrueForAll(f => f is not null && Supported(f, leadSegment)) == true ? [.. filters.OfType<SegmentFilter>()] : throw Invalid();
    }

    /// <summary>Gets the current members of a segment, oldest first.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts or leads.</returns>
    public Task<IReadOnlyList<CrmSegmentMemberDto>> MembersAsync(CrmSegment segment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(segment);
        return MembersCoreAsync(segment, cancellationToken);
    }

    /// <summary>Gets the identifiers of the current members of a segment.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers.</returns>
    public async Task<IReadOnlyList<Guid>> MemberIdsAsync(CrmSegment segment, CancellationToken cancellationToken)
    {
        var members = await MembersAsync(segment, cancellationToken).ConfigureAwait(false);
        return [.. members.Select(m => m.Id)];
    }

    private static string Name(CrmLead lead) =>
        string.IsNullOrWhiteSpace(lead.CompanyName) ? $"{lead.FirstName} {lead.LastName}".Trim() : lead.CompanyName;

    private static bool IsConsent(SegmentFilter filter) => string.Equals(filter.Field, SegmentFilters.Consent, StringComparison.Ordinal);

    private static bool SupportedConsent(SegmentFilter filter) =>
        CrmConsentValues.Channels.Contains(filter.Channel ?? "email", StringComparer.Ordinal)
        && CrmConsentValues.Purposes.Contains(filter.Purpose ?? "marketing", StringComparer.Ordinal);

    private static bool KnownField(string? field, bool leadSegment) =>
        field is not null && (leadSegment ? LeadFields.ContainsKey(field) : ContactFields.ContainsKey(field));

    private static bool Supported(SegmentFilter filter, bool leadSegment) =>
        IsConsent(filter)
            ? SupportedConsent(filter)
            : KnownField(filter.Field, leadSegment) && Operators.Contains(filter.Operator, StringComparer.Ordinal);

    private static FieldRuleViolationException Invalid() =>
        new("crm_segment_invalid", "filters", "A condition uses a field or an operator that is not supported.");

    private async Task<IReadOnlyList<CrmSegmentMemberDto>> MembersCoreAsync(CrmSegment segment, CancellationToken cancellationToken)
    {
        var filters = Read(segment.Entity, segment.Filters);
        var conditions = filters.Where(f => !IsConsent(f)).ToList();
        List<CrmSegmentMemberDto> members;
        if (string.Equals(segment.Entity, CrmSegmentEntities.Leads, StringComparison.Ordinal))
        {
            var rows = await leads.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            var matching = rows
                .Where(l => conditions.TrueForAll(f => SegmentFilters.Matches(LeadFields[f.Field!](l), f)))
                .OrderBy(l => l.Id)
                .Select(l => new CrmSegmentMemberDto(l.Id, Name(l), l.Email, l.Country));
            members = [.. matching];
        }
        else
        {
            var rows = await contacts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            var matching = rows
                .Where(c => conditions.TrueForAll(f => SegmentFilters.Matches(ContactFields[f.Field!](c), f)))
                .OrderBy(c => c.Id)
                .Select(c => new CrmSegmentMemberDto(c.Id, c.DisplayName, c.Email, c.Country));
            members = [.. matching];
        }

        foreach (var filter in filters.Where(IsConsent))
        {
            var granted = await consents.GrantedAsync(filter.Channel ?? "email", filter.Purpose ?? "marketing", cancellationToken).ConfigureAwait(false);
            members = [.. members.Where(m => granted.Contains(m.Id))];
        }

        return members;
    }
}
