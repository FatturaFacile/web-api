// <copyright file="ListCampaignRecipientsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the send log of a campaign.</summary>
/// <param name="CampaignId">The campaign.</param>
/// <param name="Grid">The grid part.</param>
/// <param name="Status">Only with this outcome.</param>
public sealed record ListCampaignRecipientsQuery(Guid CampaignId, GridRequest Grid, string? Status) : IRequest<GridResult<CampaignRecipientDto>>;
