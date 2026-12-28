// <copyright file="UpdateRatingSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Saves the policy.</summary>
/// <param name="Input">The policy.</param>
public sealed record UpdateRatingSettingsCommand(RatingSettingsInput Input) : IRequest<RatingSettingsDto>;
