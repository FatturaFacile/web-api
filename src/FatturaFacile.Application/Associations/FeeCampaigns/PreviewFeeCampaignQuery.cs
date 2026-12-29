// <copyright file="PreviewFeeCampaignQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>What every member would be charged.</summary>
/// <param name="FiscalYear">The year.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="MembershipTypeIds">The types to limit to.</param>
public sealed record PreviewFeeCampaignQuery(int? FiscalYear, DateOnly? DueDate, IReadOnlyList<Guid>? MembershipTypeIds) : IRequest<FeeCampaignPreviewDto>;
