// <copyright file="ListDonationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Lists donations (grid protocol).</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Year">The year of receipt.</param>
/// <param name="CampaignId">The campaign.</param>
/// <param name="DonorId">The donor.</param>
public sealed record ListDonationsQuery(
    GridRequest Grid,
    int? Year,
    Guid? CampaignId,
    Guid? DonorId) : IRequest<GridResult<DonationDto>>;
