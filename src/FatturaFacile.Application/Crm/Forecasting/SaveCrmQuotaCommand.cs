// <copyright file="SaveCrmQuotaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Creates or changes a quota.</summary>
public sealed record SaveCrmQuotaCommand : ICommand<CrmQuotaDto>
{
    /// <summary>Gets the quota, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the representative.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the territory.</summary>
    public Optional<Guid?> TerritoryId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? PeriodEnd { get; init; }

    /// <summary>Gets the target.</summary>
    public decimal? TargetAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
