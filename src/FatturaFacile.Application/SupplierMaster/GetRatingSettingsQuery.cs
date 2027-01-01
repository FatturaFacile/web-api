// <copyright file="GetRatingSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the policy.</summary>
public sealed record GetRatingSettingsQuery : IRequest<RatingSettingsDto>;
