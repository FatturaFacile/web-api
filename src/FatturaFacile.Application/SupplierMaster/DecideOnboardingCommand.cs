// <copyright file="DecideOnboardingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Approves or rejects an onboarding.</summary>
/// <param name="Id">The onboarding.</param>
/// <param name="Decision">approve or reject.</param>
/// <param name="Notes">The notes, required to reject.</param>
/// <param name="IpAddress">The address of the signer.</param>
/// <param name="UserAgent">The agent of the signer.</param>
public sealed record DecideOnboardingCommand(Guid Id, string? Decision, string? Notes, string? IpAddress, string? UserAgent) : IRequest<OnboardingDto>;
