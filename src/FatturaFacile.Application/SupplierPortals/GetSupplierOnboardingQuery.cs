// <copyright file="GetSupplierOnboardingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One portal onboarding.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetSupplierOnboardingQuery(Guid Id) : IRequest<SupplierPortalOnboardingDto>;
