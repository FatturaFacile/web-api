// <copyright file="CustomerHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.DebtCollection.PaymentPlans;

namespace FatturaFacile.Application.DebtCollection.History;

/// <summary>The dunning and recovery history shown in the customer record.</summary>
public sealed record CustomerHistoryDto
{
    /// <summary>Gets the customer.</summary>
    public HistoryCustomerDto Customer { get; init; } = new(Guid.Empty, string.Empty, string.Empty, Pec: null, Email: null);

    /// <summary>Gets the figures.</summary>
    public HistorySummaryDto Summary { get; init; } = new(OpenOverdue: [], CurrentLevel: null, InterestAccrued: [], FeesCharged: [], ActiveExclusions: 0, ActivePlans: 0);

    /// <summary>Gets the notices with their PEC receipts, newest first.</summary>
    public IReadOnlyList<NoticeDto> Notices { get; init; } = [];

    /// <summary>Gets the enforcement dossiers, newest first.</summary>
    public IReadOnlyList<DossierDto> Dossiers { get; init; } = [];

    /// <summary>Gets the exclusions, newest first.</summary>
    public IReadOnlyList<ExclusionDto> Exclusions { get; init; } = [];

    /// <summary>Gets the payment plans, newest first.</summary>
    public IReadOnlyList<PaymentPlanDto> Plans { get; init; } = [];

    /// <summary>Gets the chronology, the latest 200 events, newest first.</summary>
    public IReadOnlyList<DunningEventDto> Timeline { get; init; } = [];
}
