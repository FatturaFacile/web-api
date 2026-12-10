// <copyright file="AiTokenBudget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// A monthly token and cost cap of the company, a department, a user or a feature (table "ai_token_budgets"): no user, no
/// department and the feature "all" together mean the whole company.
/// </summary>
public sealed class AiTokenBudget : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The level of a budget of one user.</summary>
    public const string LevelUser = "user";

    /// <summary>The level of a budget of one department.</summary>
    public const string LevelDepartment = "department";

    /// <summary>The level of a budget of one feature.</summary>
    public const string LevelFeature = "feature";

    /// <summary>The level of the budget of the whole company.</summary>
    public const string LevelTenant = "tenant";

    /// <summary>The only supported period.</summary>
    public const string PeriodMonthly = "monthly";

    /// <summary>The length of a currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>The highest token limit.</summary>
    public const long MaxTokenLimit = 100_000_000_000L;

    /// <summary>The highest cost limit.</summary>
    public const decimal MaxCostLimit = 100_000_000m;

    /// <summary>Gets the currencies a budget accepts.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR"];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the department the budget applies to.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the user the budget applies to.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the feature the budget applies to, "all" for every feature.</summary>
    public string FeatureCode { get; set; } = FeatureCodes.All;

    /// <summary>Gets or sets the period type.</summary>
    public string PeriodType { get; set; } = PeriodMonthly;

    /// <summary>Gets or sets the currency of the cost limit.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the token limit per month.</summary>
    public long? MonthlyTokenLimit { get; set; }

    /// <summary>Gets or sets the cost limit per month.</summary>
    public decimal? MonthlyCostLimit { get; set; }

    /// <summary>Gets or sets the percentage of the limit at which an alert is sent.</summary>
    public int AlertThresholdPercent { get; set; } = 80;

    /// <summary>Gets or sets a value indicating whether a used up budget blocks the calls.</summary>
    public bool HardCapEnabled { get; set; } = true;

    /// <summary>Gets or sets when the last alert was sent.</summary>
    public DateTime? LastAlertSentAt { get; set; }

    /// <summary>Gets the most specific scope of the budget: user, department, feature or tenant.</summary>
    public string Level => (UserId, DepartmentId) switch
    {
        ({ }, _) => LevelUser,
        (null, { }) => LevelDepartment,
        _ when string.Equals(FeatureCode, FeatureCodes.All, StringComparison.Ordinal) => LevelTenant,
        _ => LevelFeature,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
