// <copyright file="VendorRatingMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Turns stored ratings into what the screens show.</summary>
public static class VendorRatingMapping
{
    private static readonly JsonSerializerOptions s_json = new(JsonSerializerDefaults.Web);

    /// <summary>Writes a stored value.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, s_json);

    /// <summary>The KPI breakdown of a snapshot.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The KPIs.</returns>
    public static IReadOnlyList<VendorRatingKpiDto> Kpis(VendorRatingSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return Read<List<VendorRatingKpiDto>>(snapshot.Kpis) ?? [];
    }

    /// <summary>The blocking issues of a snapshot.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The issues.</returns>
    public static IReadOnlyList<BlockingIssueDto> Blocking(VendorRatingSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return Read<List<BlockingIssueDto>>(snapshot.BlockingReasons) ?? [];
    }

    /// <summary>The profile a snapshot was computed with.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The values.</returns>
    public static VendorRatingProfileValuesDto? Profile(VendorRatingSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return Read<VendorRatingProfileValuesDto>(snapshot.Profile);
    }

    /// <summary>The values of rules.</summary>
    /// <param name="rules">The rules.</param>
    /// <returns>The values.</returns>
    public static VendorRatingProfileValuesDto Values(VendorRatingRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return new(
            new(VendorRatingMath.Text(rules.Delivery)!, VendorRatingMath.Text(rules.Quality)!, VendorRatingMath.Text(rules.Price)!, VendorRatingMath.Text(rules.Compliance)!),
            new(VendorRatingMath.Text(rules.ThresholdA)!, VendorRatingMath.Text(rules.ThresholdB)!, VendorRatingMath.Text(rules.ThresholdC)!),
            rules.WindowMonths);
    }

    /// <summary>A stored profile.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The DTO.</returns>
    public static VendorRatingProfileDto ToDto(VendorRatingProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var values = Values(VendorRatingMath.Of(profile));
        return new(profile.Id, values.Weights, values.Thresholds, values.WindowMonths, profile.UpdatedBy, profile.UpdatedAt);
    }

    /// <summary>A stored snapshot.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <returns>The DTO.</returns>
    public static VendorRatingSnapshotDto ToDto(VendorRatingSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return new(
            snapshot.Id,
            snapshot.SupplierId,
            snapshot.PeriodFrom,
            snapshot.PeriodTo,
            snapshot.Trigger,
            VendorRatingMath.Text(snapshot.TotalScore),
            snapshot.Tier,
            VendorRatingMath.Text(snapshot.PreviousScore),
            snapshot.PreviousTier,
            VendorRatingMath.Text(snapshot.ScoreDelta),
            snapshot.IsLatest,
            Kpis(snapshot),
            Profile(snapshot),
            Blocking(snapshot),
            snapshot.ComputedAt);
    }

    private static T? Read<T>(string json)
        where T : class => string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<T>(json, s_json);
}
