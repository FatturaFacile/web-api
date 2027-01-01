// <copyright file="GetOnboardingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the newest onboarding of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetOnboardingQuery(Guid SupplierId) : IRequest<OnboardingDto?>;
