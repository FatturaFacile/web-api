// <copyright file="GetFeeNoticesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The payment notices of a campaign, or of one member.</summary>
/// <param name="CampaignId">The campaign.</param>
/// <param name="ItemId">The item; every charged item when null.</param>
public sealed record GetFeeNoticesQuery(Guid CampaignId, Guid? ItemId) : IRequest<AssociationFileDto>;
