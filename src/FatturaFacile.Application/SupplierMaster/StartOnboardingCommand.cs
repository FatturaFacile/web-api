// <copyright file="StartOnboardingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Starts (or returns the open) onboarding of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record StartOnboardingCommand(Guid SupplierId) : IRequest<OnboardingDto>;
