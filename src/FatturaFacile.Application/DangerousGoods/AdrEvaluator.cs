// <copyright file="AdrEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The ADR evaluation of a load: points, mixed loading, driver and vehicle checks.</summary>
/// <param name="assembler">The line assembler.</param>
/// <param name="rules">The mixed loading rules.</param>
/// <param name="texts">The translated texts.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The active company.</param>
public sealed class AdrEvaluator(
    AdrLineAssembler assembler,
    IRepository<AdrMixedLoadingRule> rules,
    DangerousGoodsTexts texts,
    IRepository<Tenant> tenants,
    ITenantProvider tenant)
{
    /// <summary>Formats the official description of ADR 5.4.1.1.1.</summary>
    /// <param name="line">The line.</param>
    /// <param name="language">The language.</param>
    /// <param name="environmentallyHazardous">The environmental hazard phrase.</param>
    /// <returns>The description.</returns>
    public static string Describe(AdrLine line, string language, string environmentallyHazardous)
    {
        ArgumentNullException.ThrowIfNull(line);
        var name = (line.ProperShippingNames.GetValueOrDefault(language) ?? line.ProperShippingNames.GetValueOrDefault("en") ?? line.Label).ToUpperInvariant();
        var technical = line.TechnicalNames.GetValueOrDefault(language) ?? line.TechnicalNames.GetValueOrDefault("en");
        var subsidiary = line.Labels.Where(l => !string.Equals(l, line.HazardClass, StringComparison.Ordinal)).ToList();
        var parts = new List<string>
        {
            "UN " + line.UnNumber + " " + name + (technical is null ? string.Empty : " (" + technical + ")"),
            line.HazardClass + (subsidiary.Count == 0 ? string.Empty : " (" + string.Join(", ", subsidiary) + ")"),
        };
        if (!string.IsNullOrEmpty(line.PackingGroup))
        {
            parts.Add(line.PackingGroup);
        }

        if (!string.IsNullOrEmpty(line.TunnelCode))
        {
            parts.Add("(" + line.TunnelCode + ")");
        }

        if (line.EnvironmentallyHazardous)
        {
            parts.Add(environmentallyHazardous);
        }

        return string.Join(", ", parts);
    }

    /// <summary>Evaluates a load.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="driver">The assigned driver certificate.</param>
    /// <param name="vehicle">The assigned vehicle.</param>
    /// <param name="date">The day of the transport.</param>
    /// <param name="requestedLanguage">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public async Task<AdrEvaluationDto> EvaluateAsync(
        IReadOnlyList<AdrLoadRow> rows,
        AdrDriverCertificate? driver,
        AdrVehicleProfile? vehicle,
        DateOnly date,
        string? requestedLanguage,
        CancellationToken cancellationToken)
    {
        var (lines, unclassified) = await assembler.AssembleAsync(rows, cancellationToken).ConfigureAwait(false);
        var country = tenant.TenantId is { } tenantId ? (await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false))?.Country : null;
        var language = DangerousGoodsTexts.Language(requestedLanguage, country);
        var points = AdrPointsCalculator.Calculate(lines);
        var violations = MixedLoadingValidator.Validate(lines, await RulesAsync(cancellationToken).ConfigureAwait(false));
        var driverIssues = points.RequiresFullAdr ? DriverIssues(lines, driver, date) : [];
        var vehicleIssues = points.RequiresFullAdr ? VehicleIssues(points, vehicle, date) : [];

        var warnings = points.Warnings.ToList();
        warnings.AddRange(unclassified.Select(id => Issue("UN_ENTRY_MISSING", "warning", ("product_id", id))));
        warnings.AddRange(driverIssues);
        warnings.AddRange(vehicleIssues);
        warnings.AddRange(violations.Where(v => IsConditional(v)).Select(v => Issue(
            "MIXED_LOADING_SEGREGATION", "warning", ("line_a", v.LineA), ("line_b", v.LineB), ("class_a", v.ClassA), ("class_b", v.ClassB))));

        var translated = new List<AdrWarningDto>();
        foreach (var warning in warnings)
        {
            translated.Add(warning with { Text = await texts.TextAsync(language, "ADR.WARN." + warning.Code, warning.Context, cancellationToken).ConfigureAwait(false) });
        }

        var described = new List<AdrViolationDto>();
        foreach (var violation in violations)
        {
            var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["class_a"] = violation.ClassA, ["class_b"] = violation.ClassB };
            described.Add(violation with { Reason = await texts.TextAsync(language, "ADR.REASON." + violation.ReasonCode, values, cancellationToken).ConfigureAwait(false) });
        }

        var requirements = new List<AdrRequirementDto>();
        foreach (var code in points.Requirements)
        {
            requirements.Add(new AdrRequirementDto(code, await texts.TextAsync(language, "ADR.REQ." + code, values: null, cancellationToken).ConfigureAwait(false)));
        }

        var hazardous = await texts.TextAsync(language, "ADR.PRINT.ENVIRONMENTALLY_HAZARDOUS", values: null, cancellationToken).ConfigureAwait(false);
        var statements = new List<string>();
        if (!points.RequiresFullAdr && points.TotalPoints > 0m)
        {
            var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["points"] = Number(points.TotalPoints), ["threshold"] = Number(points.Threshold) };
            statements.Add(await texts.TextAsync(language, "ADR.PRINT.EXEMPTION_1136", values, cancellationToken).ConfigureAwait(false));
        }

        if (points.LimitedQuantityGrossKg > 0m)
        {
            var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["kg"] = Number(points.LimitedQuantityGrossKg) };
            statements.Add(await texts.TextAsync(language, "ADR.PRINT.LIMITED_QUANTITIES", values, cancellationToken).ConfigureAwait(false));
        }

        return new AdrEvaluationDto
        {
            Language = language,
            Points = points,
            MixedLoading = new AdrMixedLoadingDto(
                violations.Any(IsProhibited),
                violations.Any(IsConditional),
                described),
            Driver = new AdrDriverCheckDto(points.RequiresFullAdr, points.RequiresFullAdr ? driverIssues.Count == 0 : null, driver?.Id),
            Vehicle = new AdrVehicleCheckDto(points.RequiresFullAdr, points.RequiresFullAdr ? vehicleIssues.Count == 0 : null, vehicle?.Id),
            Lines = [.. lines.Select(line => Summary(line, language, hazardous))],
            Statements = statements,
            Requirements = requirements,
            Warnings = translated,
            Blocked = violations.Any(IsProhibited),
            HasDangerousGoods = lines.Count > 0,
        };
    }

    private static bool IsProhibited(AdrViolationDto violation) => string.Equals(violation.Rule, MixedLoadingValidator.Prohibited, StringComparison.Ordinal);

    private static bool IsConditional(AdrViolationDto violation) => string.Equals(violation.Rule, MixedLoadingValidator.Conditional, StringComparison.Ordinal);

    private static bool NeedsOwnCertificate(string hazardClass, HashSet<string> covered) =>
        string.Equals(hazardClass, "1", StringComparison.Ordinal)
        || string.Equals(hazardClass, "7", StringComparison.Ordinal)
        || (!covered.Contains("base") && !covered.Contains("*"));

    private static (string First, string Second) Pair(AdrMixedLoadingRule rule) =>
        string.CompareOrdinal(rule.ClassA, rule.ClassB) <= 0 ? (rule.ClassA, rule.ClassB) : (rule.ClassB, rule.ClassA);

    private static string Number(decimal value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    private static AdrEvaluationLineDto Summary(AdrLine line, string language, string hazardous) => new()
    {
        Key = line.Key,
        ProductId = line.ProductId,
        UnNumber = line.UnNumber,
        HazardClass = line.HazardClass,
        Labels = line.Labels,
        PackingGroup = line.PackingGroup,
        TransportCategory = line.TransportCategory,
        TunnelCode = line.TunnelCode,
        NetQuantity = line.NetQuantity(),
        QuantityBasis = line.Basis,
        IsLimitedQuantity = line.IsLimitedQuantity,
        IsExceptedQuantity = line.IsExceptedQuantity,
        OfficialDescription = Describe(line, language, hazardous),
    };

    private static AdrWarningDto Issue(string code, string severity, params (string Key, object? Value)[] context) =>
        new(code, severity, context.ToDictionary(c => c.Key, c => c.Value, StringComparer.Ordinal));

    private static List<AdrWarningDto> DriverIssues(IReadOnlyList<AdrLine> lines, AdrDriverCertificate? driver, DateOnly date)
    {
        if (driver is null)
        {
            return [Issue("DRIVER_CERTIFICATE_MISSING", "error")];
        }

        var issues = new List<AdrWarningDto>();
        if (driver.CfpAdrExpiryDate < date)
        {
            issues.Add(Issue("DRIVER_CFP_EXPIRED", "error", ("driver", driver.DriverName), ("expiry", driver.CfpAdrExpiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }

        var covered = driver.CfpAdrClasses.ToHashSet(StringComparer.Ordinal);
        var uncovered = lines.Select(l => l.HazardClass.Split('.')[0])
            .Where(c => !covered.Contains(c) && NeedsOwnCertificate(c, covered))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (uncovered.Count > 0)
        {
            issues.Add(Issue("DRIVER_CFP_CLASS_NOT_COVERED", "error", ("driver", driver.DriverName), ("classes", string.Join(", ", uncovered))));
        }

        return issues;
    }

    private static List<AdrWarningDto> VehicleIssues(AdrPointsDto points, AdrVehicleProfile? vehicle, DateOnly date)
    {
        if (vehicle is null)
        {
            return [Issue("VEHICLE_PROFILE_MISSING", "error")];
        }

        var issues = new List<AdrWarningDto>();
        var plate = ("plate", (object?)vehicle.LicensePlate);
        if (!vehicle.HasOrangePlates)
        {
            issues.Add(Issue("ORANGE_PLATES_MISSING", "error", plate));
        }

        if (!vehicle.HasAdrEquipmentKit)
        {
            issues.Add(Issue("ADR_KIT_MISSING", "error", plate));
        }

        if (vehicle.AdrVehicleCertificateExpiry is { } expiry && expiry < date)
        {
            issues.Add(Issue("VEHICLE_CERTIFICATE_EXPIRED", "error", plate, ("expiry", expiry.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }

        if (vehicle.TunnelPermitCategory is { } category && points.RestrictiveTunnelCode is { } code && !AdrCodes.MayPass(code, category))
        {
            issues.Add(Issue("TUNNEL_CATEGORY_FORBIDDEN", "warning", ("code", code), ("category", category)));
        }

        return issues;
    }

    private async Task<IReadOnlyList<AdrMixedLoadingRule>> RulesAsync(CancellationToken cancellationToken)
    {
        // A company rule replaces the global one of the same pair of classes.
        var all = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(r => r.TenantId is null ? 0 : 1)
            .GroupBy(Pair)
            .Select(g => g.Last())];
    }
}
