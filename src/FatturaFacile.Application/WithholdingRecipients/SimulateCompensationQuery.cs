// <copyright file="SimulateCompensationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Simulates the withholdings of an amount without saving anything.</summary>
/// <param name="RecipientProfileId">The recipient; empty for an ad-hoc simulation.</param>
/// <param name="Facts">The facts.</param>
public sealed record SimulateCompensationQuery(Guid? RecipientProfileId, CompensationFacts Facts) : IRequest<CompensationSimulationDto>;
