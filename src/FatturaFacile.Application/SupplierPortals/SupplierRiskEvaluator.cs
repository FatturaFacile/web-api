// <copyright file="SupplierRiskEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The risk flag of a supplier. Points add up from facts: expired or expiring documents, missing mandatory documents
/// of an approved supplier, failed, pending or outdated checks, a blocked onboarding, an expired qualification.
/// </summary>
/// <param name="profiles">The risk flags.</param>
/// <param name="checks">The checks.</param>
/// <param name="documents">The documents.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="reader">The requirement reader.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierRiskEvaluator(
    IRepository<SupplierRiskProfile> profiles,
    IRepository<SupplierCheck> checks,
    IRepository<SupplierDocumentSubmission> documents,
    IRepository<SupplierPortalOnboarding> onboardings,
    SupplierOnboardingReader reader,
    TimeProvider clock)
{
    private static readonly JsonSerializerOptions ReasonFormat = new(JsonSerializerDefaults.Web);

    /// <summary>The level of a total of points.</summary>
    /// <param name="score">The points.</param>
    /// <returns>The level.</returns>
    public static string LevelOf(int score) => score switch
    {
        >= 100 => "critical",
        >= 50 => "high",
        >= 20 => "medium",
        > 0 => "low",
        _ => "none",
    };

    /// <summary>Presents a risk flag.</summary>
    /// <param name="profile">The flag.</param>
    /// <param name="supplierName">The supplier name.</param>
    /// <returns>The view.</returns>
    public static SupplierRiskProfileDto ToDto(SupplierRiskProfile profile, string? supplierName)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var reasons = JsonSerializer.Deserialize<List<SupplierRiskReasonDto>>(profile.Reasons, ReasonFormat) ?? [];
        return new SupplierRiskProfileDto(profile.Id, profile.SupplierId, supplierName, profile.Level, profile.Score, reasons, profile.EvaluatedAt);
    }

    /// <summary>Presents a check.</summary>
    /// <param name="check">The check.</param>
    /// <returns>The view.</returns>
    public static SupplierCheckDto ToDto(SupplierCheck check)
    {
        ArgumentNullException.ThrowIfNull(check);
        return new SupplierCheckDto(check.Id, check.SupplierId, check.CheckType, check.Result, check.CheckedAt, check.ValidUntil, check.Notes, check.CreatedAt);
    }

    /// <summary>The newest check of every kind.</summary>
    /// <param name="rows">The checks of one supplier.</param>
    /// <returns>The newest of each kind, by kind.</returns>
    public static IReadOnlyList<SupplierCheck> Newest(IEnumerable<SupplierCheck> rows) =>
    [
        .. rows.GroupBy(c => c.CheckType, StringComparer.Ordinal)
            .Select(g => g.OrderByDescending(c => c.CheckedAt ?? DateOnly.MinValue).ThenByDescending(c => c.CreatedAt ?? DateTime.MaxValue).First())
            .OrderBy(c => c.CheckType, StringComparer.Ordinal),
    ];

    /// <summary>The newest check of every kind of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="pending">A check not saved yet, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checks.</returns>
    public async Task<IReadOnlyList<SupplierCheck>> LatestChecksAsync(Guid supplierId, SupplierCheck? pending, CancellationToken cancellationToken)
    {
        var rows = await checks.ListAsync(c => c.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        return Newest(pending is null ? rows : [.. rows, pending]);
    }

    /// <summary>Recalculates the flag of a supplier; the caller saves.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="pending">A check not saved yet, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flag.</returns>
    public Task<SupplierRiskProfile> EvaluateAsync(Supplier supplier, SupplierCheck? pending, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return EvaluateCoreAsync(supplier, pending, cancellationToken);
    }

    private static IEnumerable<SupplierRiskReasonDto> ReasonsOf(SupplierCheck check, DateOnly today)
    {
        if (string.Equals(check.Result, SupplierPortalVocabulary.Failed, StringComparison.Ordinal))
        {
            var (code, points) = check.CheckType switch
            {
                "vat_status" => ("vat_blocked", 60),
                "vies_vat" => ("vat_invalid", 40),
                "sanctions" => ("sanctions_hit", 100),
                _ => ("check_failed", 50),
            };
            yield return new SupplierRiskReasonDto(code, points, check.CheckType);
        }
        else if (string.Equals(check.Result, SupplierPortalVocabulary.Pending, StringComparison.Ordinal))
        {
            yield return new SupplierRiskReasonDto("check_pending", 5, check.CheckType);
        }
        else if (check.ValidUntil is { } until && until < today)
        {
            yield return new SupplierRiskReasonDto("check_outdated", 10, check.CheckType);
        }
    }

    private async Task<SupplierRiskProfile> EvaluateCoreAsync(Supplier supplier, SupplierCheck? pending, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var reasons = await DocumentReasonsAsync(supplier, today, cancellationToken).ConfigureAwait(false);
        foreach (var check in await LatestChecksAsync(supplier.Id, pending, cancellationToken).ConfigureAwait(false))
        {
            reasons.AddRange(ReasonsOf(check, today));
        }

        if (string.Equals(supplier.QualificationStatus, SupplierQualificationStatuses.Expired, StringComparison.Ordinal))
        {
            reasons.Add(new SupplierRiskReasonDto("qualification_expired", 20, Detail: null));
        }

        var score = reasons.Sum(r => r.Points);
        var found = await profiles.ListAsync(p => p.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        var profile = found.Count > 0 ? found[0] : null;
        var isNew = profile is null;
        if (profile is null)
        {
            profile = new SupplierRiskProfile { SupplierId = supplier.Id };
            profile.AssignTenant(supplier.TenantId);
        }

        profile.Level = LevelOf(score);
        profile.Score = score;
        profile.Reasons = JsonSerializer.Serialize(reasons, ReasonFormat);
        profile.EvaluatedAt = clock.GetUtcNow().UtcDateTime;
        if (isNew)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        return profile;
    }

    private async Task<List<SupplierRiskReasonDto>> DocumentReasonsAsync(Supplier supplier, DateOnly today, CancellationToken cancellationToken)
    {
        var reasons = new List<SupplierRiskReasonDto>();
        var found = await onboardings.ListAsync(o => o.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        var onboarding = found.Count > 0 ? found[0] : null;
        var rows = await documents.ListAsync(d => d.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        var applicable = await reader.RequirementsAsync(supplier, onboarding?.Country ?? "IT", cancellationToken).ConfigureAwait(false);
        var accepted = rows.Where(d => string.Equals(d.Status, SupplierPortalVocabulary.Accepted, StringComparison.Ordinal)).ToList();
        var covered = accepted.Where(d => d.ExpiresAt is not { } end || end >= today).Select(d => d.RequirementId).ToHashSet();

        var expired = applicable
            .Where(r => r.IsMandatory && !covered.Contains(r.Id) && accepted.Exists(d => d.RequirementId == r.Id))
            .ToList();
        reasons.AddRange(expired.Take(2).Select(r => new SupplierRiskReasonDto("document_expired", 40, r.Code)));

        var expiring = accepted
            .Select(d => (Document: d, Requirement: applicable.FirstOrDefault(r => r.Id == d.RequirementId)))
            .Where(x => x.Document.ExpiresAt is { } end && end >= today && end <= today.AddDays(x.Requirement?.AlertDays ?? 30))
            .Take(3);
        reasons.AddRange(expiring.Select(x => new SupplierRiskReasonDto("document_expiring", 10, x.Requirement?.Code)));

        if (onboarding is not null && string.Equals(onboarding.Status, SupplierPortalVocabulary.Approved, StringComparison.Ordinal))
        {
            reasons.AddRange(applicable
                .Where(r => r.IsMandatory && !covered.Contains(r.Id) && !expired.Contains(r))
                .Select(r => new SupplierRiskReasonDto("document_missing", 20, r.Code)));
        }

        if (onboarding is not null && string.Equals(onboarding.Status, SupplierPortalVocabulary.Blocked, StringComparison.Ordinal))
        {
            reasons.Add(new SupplierRiskReasonDto("onboarding_blocked", 100, Detail: null));
        }

        return reasons;
    }
}
