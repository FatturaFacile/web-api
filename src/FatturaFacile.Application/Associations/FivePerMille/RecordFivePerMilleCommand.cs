// <copyright file="RecordFivePerMilleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Records an allocation of the 5x1000 received.</summary>
/// <param name="ReferenceYear">The reference year.</param>
/// <param name="ReceivedOn">The day.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="Notes">The notes.</param>
public sealed record RecordFivePerMilleCommand(
    string? ReferenceYear,
    DateOnly? ReceivedOn,
    decimal? Amount,
    string? PaymentMethod,
    string? Notes) : IRequest<FivePerMilleAllocationDto>;
