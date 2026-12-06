// <copyright file="JournalLineRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A line of the body of a journal request, with the values as the client sent them (Laravel "lines.*" of
/// "StoreJournalEntryRequest").
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="DebitAmount">The debit.</param>
/// <param name="CreditAmount">The credit.</param>
/// <param name="Description">The description.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="PartnerType">The partner type.</param>
/// <param name="PartnerId">The partner.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="CompetenceStartDate">The first day of the period of competence.</param>
/// <param name="CompetenceEndDate">The last day of the period of competence.</param>
public sealed record JournalLineRequest(
    Guid? AccountId,
    decimal? DebitAmount,
    decimal? CreditAmount,
    string? Description,
    Guid? CostCenterId,
    Guid? ProfitCenterId,
    string? PartnerType,
    Guid? PartnerId,
    Guid? ProjectId,
    DateOnly? CompetenceStartDate,
    DateOnly? CompetenceEndDate)
{
    /// <summary>
    /// Converts the line to a line to post.
    /// </summary>
    /// <returns>The line.</returns>
    public JournalPostingLine ToPostingLine() => new()
    {
        AccountId = AccountId ?? Guid.Empty,
        DebitAmount = DebitAmount ?? 0m,
        CreditAmount = CreditAmount ?? 0m,
        Description = Description,
        CostCenterId = CostCenterId,
        ProfitCenterId = ProfitCenterId,
        PartnerType = PartnerType,
        PartnerId = PartnerId,
        ProjectId = ProjectId,
        CompetenceStartDate = CompetenceStartDate,
        CompetenceEndDate = CompetenceEndDate,
    };
}
