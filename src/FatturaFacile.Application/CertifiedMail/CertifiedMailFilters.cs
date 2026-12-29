// <copyright file="CertifiedMailFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Filters and sorting of the lists.
/// </summary>
public static class CertifiedMailFilters
{
    /// <summary>An identifier filter; a value that is not an identifier matches nothing.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The identifier or the empty one.</returns>
    public static Guid Id(string? value) => Guid.TryParse(value, out var id) ? id : Guid.Empty;

    /// <summary>The start of a day filter.</summary>
    /// <param name="value">yyyy-MM-dd.</param>
    /// <returns>Null when not a date.</returns>
    public static DateTime? DayStart(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
            : null;

    /// <summary>The end of a day filter.</summary>
    /// <param name="value">yyyy-MM-dd.</param>
    /// <returns>Null when not a date.</returns>
    public static DateTime? DayEnd(string? value) => DayStart(value)?.AddDays(1).AddTicks(-1);

    /// <summary>Applies the inbox filters.</summary>
    /// <param name="query">The messages.</param>
    /// <param name="attachments">The attachments, searched for the text.</param>
    /// <param name="request">The filters.</param>
    /// <returns>The filtered messages.</returns>
    public static IQueryable<CertifiedMessage> Apply(
        IQueryable<CertifiedMessage> query,
        IQueryable<CertifiedMessageAttachment> attachments,
        ListMessagesQuery request)
    {
        ArgumentNullException.ThrowIfNull(request);
        query = Columns(query, request);
        query = Links(query, request.LinkedEntityType, request.LinkedEntityId);
        if (DayStart(request.DateFrom) is { } from)
        {
            query = query.Where(m => m.ReceivedAt >= from);
        }

        if (DayEnd(request.DateTo) is { } to)
        {
            query = query.Where(m => m.ReceivedAt <= to);
        }

        if (request.Escalated)
        {
            query = query.Where(m => m.EscalationLevel > 0 && m.AcknowledgedAt == null);
        }

        if (request.UnverifiedSignature)
        {
            query = query.Where(m => m.SignatureStatus != CertifiedMailVocabulary.SignatureValid);
        }

        return string.IsNullOrWhiteSpace(request.Search) ? query : Search(query, attachments, request.Search.Trim().ToUpperInvariant());
    }

    /// <summary>Sorts the inbox; by default the latest delivery first.</summary>
    /// <param name="query">The messages.</param>
    /// <param name="sort">The sort expression.</param>
    /// <returns>The ordered messages.</returns>
    public static IQueryable<CertifiedMessage> Order(IQueryable<CertifiedMessage> query, string? sort)
    {
        var text = string.IsNullOrEmpty(sort) ? "-received_at" : sort;
        var descending = text[0] == '-';
        var ordered = text.TrimStart('-') switch
        {
            "next_due_at" => descending ? query.OrderByDescending(m => m.NextDueAt) : query.OrderBy(m => m.NextDueAt),
            "created_at" => descending ? query.OrderByDescending(m => m.CreatedAt) : query.OrderBy(m => m.CreatedAt),

            // SQLite cannot order decimals.
            "amount" => descending ? query.OrderByDescending(m => (double?)m.Amount) : query.OrderBy(m => (double?)m.Amount),
            _ => descending ? query.OrderByDescending(m => m.ReceivedAt) : query.OrderBy(m => m.ReceivedAt),
        };
        return ordered.ThenByDescending(m => m.Id);
    }

    private static IQueryable<CertifiedMessage> Columns(IQueryable<CertifiedMessage> query, ListMessagesQuery request)
    {
        if (!string.IsNullOrEmpty(request.AccountId))
        {
            var account = Id(request.AccountId);
            query = query.Where(m => m.AccountId == account);
        }

        if (!string.IsNullOrEmpty(request.AssignedUserId))
        {
            var user = Id(request.AssignedUserId);
            query = query.Where(m => m.AssignedUserId == user);
        }

        if (!string.IsNullOrEmpty(request.Direction))
        {
            query = query.Where(m => m.Direction == request.Direction);
        }

        if (!string.IsNullOrEmpty(request.ProviderType))
        {
            query = query.Where(m => m.ProviderType == request.ProviderType);
        }

        if (!string.IsNullOrEmpty(request.ActCategory))
        {
            query = query.Where(m => m.ActCategory == request.ActCategory);
        }

        if (!string.IsNullOrEmpty(request.UrgencyLevel))
        {
            query = query.Where(m => m.UrgencyLevel == request.UrgencyLevel);
        }

        if (!string.IsNullOrEmpty(request.TriageStatus))
        {
            query = query.Where(m => m.TriageStatus == request.TriageStatus);
        }

        if (!string.IsNullOrEmpty(request.PreservationState))
        {
            query = query.Where(m => m.PreservationState == request.PreservationState);
        }

        if (!string.IsNullOrEmpty(request.SignatureStatus))
        {
            query = query.Where(m => m.SignatureStatus == request.SignatureStatus);
        }

        return query;
    }

    private static IQueryable<CertifiedMessage> Links(IQueryable<CertifiedMessage> query, string? type, string? id)
    {
        var any = string.IsNullOrEmpty(id);
        Guid? wanted = any ? null : Id(id);
        return type switch
        {
            CertifiedMailVocabulary.Customer => query.Where(m => any ? m.CustomerId != null : m.CustomerId == wanted),
            CertifiedMailVocabulary.Supplier => query.Where(m => any ? m.SupplierId != null : m.SupplierId == wanted),
            CertifiedMailVocabulary.Employee => query.Where(m => any ? m.EmployeeId != null : m.EmployeeId == wanted),
            CertifiedMailVocabulary.LegalCase => query.Where(m => any ? m.LegalCaseId != null : m.LegalCaseId == wanted),
            CertifiedMailVocabulary.Project => query.Where(m => any ? m.ProjectId != null : m.ProjectId == wanted),
            _ => query,
        };
    }

    private static IQueryable<CertifiedMessage> Search(IQueryable<CertifiedMessage> query, IQueryable<CertifiedMessageAttachment> attachments, string needle)
    {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1067 // Translated to SQL: culture and comparison overloads are not translatable, and one predicate covers every column.
        return query.Where(m => (m.Subject ?? string.Empty).ToUpper().Contains(needle)
            || (m.FromAddress ?? string.Empty).ToUpper().Contains(needle)
            || (m.Summary ?? string.Empty).ToUpper().Contains(needle)
            || (m.CaseReference ?? string.Empty).ToUpper().Contains(needle)
            || (m.IssuingAuthority ?? string.Empty).ToUpper().Contains(needle)
            || (m.TaxId ?? string.Empty).ToUpper().Contains(needle)
            || (m.BodyText ?? string.Empty).ToUpper().Contains(needle)
            || attachments.Any(a => a.MessageId == m.Id && (a.ExtractedText ?? string.Empty).ToUpper().Contains(needle)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1067
    }
}
