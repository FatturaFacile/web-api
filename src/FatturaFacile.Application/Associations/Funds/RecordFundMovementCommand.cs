// <copyright file="RecordFundMovementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Allocates to or releases from a fund.</summary>
/// <param name="FundId">The fund.</param>
/// <param name="Direction">Inflow or outflow.</param>
/// <param name="Amount">The amount.</param>
/// <param name="MovedOn">The day.</param>
/// <param name="Description">The description.</param>
public sealed record RecordFundMovementCommand(
    Guid FundId,
    string? Direction,
    decimal? Amount,
    DateOnly? MovedOn,
    string? Description) : IRequest<FundMovementDto>;
