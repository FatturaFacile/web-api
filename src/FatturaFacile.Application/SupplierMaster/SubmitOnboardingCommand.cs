// <copyright file="SubmitOnboardingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Submits an onboarding.</summary>
/// <param name="Id">The onboarding.</param>
public sealed record SubmitOnboardingCommand(Guid Id) : IRequest<OnboardingDto>;
