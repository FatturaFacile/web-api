// <copyright file="RecordCampaignExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>Records a cost of a campaign and posts it to the general ledger.</summary>
/// <param name="CampaignId">The campaign.</param>
/// <param name="IncurredOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ExpenseAccountId">The expense account, the one of the campaign when null.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="CategoryId">The expense category.</param>
public sealed record RecordCampaignExpenseCommand(
    Guid CampaignId,
    DateOnly? IncurredOn,
    string? Description,
    decimal? Amount,
    Guid? ExpenseAccountId,
    string? PaymentMethod,
    Guid? CategoryId) : IRequest<CampaignExpenseDto>;
