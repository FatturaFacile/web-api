// <copyright file="ExchangeRateSyncRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// One run of a rate provider ("exchange_rate_sync_runs", Laravel "ExchangeRateSyncRun"): the provider, its status and trigger, the
/// times, the rates and derived rates stored and the error of a failure.
/// </summary>
public sealed class ExchangeRateSyncRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest error text kept.</summary>
    public const int ErrorMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the provider, one of <see cref="ExchangeRateProviders"/>.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, one of <see cref="ExchangeRateSyncStatuses"/>.</summary>
    public string Status { get; set; } = ExchangeRateSyncStatuses.Queued;

    /// <summary>Gets or sets the trigger, one of <see cref="ExchangeRateSyncTriggers"/>.</summary>
    public string Trigger { get; set; } = ExchangeRateSyncTriggers.Manual;

    /// <summary>Gets or sets who asked for the run.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets when the run started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the run ended.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <summary>Gets or sets the number of rates stored.</summary>
    public int RatesCount { get; set; }

    /// <summary>Gets or sets the number of derived rates stored.</summary>
    public int DerivedCount { get; set; }

    /// <summary>Gets or sets the day of the latest rate stored.</summary>
    public DateOnly? LatestRateDate { get; set; }

    /// <summary>Gets or sets the error of a failed run.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets a value indicating whether the run is queued or running.</summary>
    public bool IsActive => string.Equals(Status, ExchangeRateSyncStatuses.Queued, StringComparison.Ordinal)
        || string.Equals(Status, ExchangeRateSyncStatuses.Running, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
