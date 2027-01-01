// <copyright file="InviteSupplierOnboardingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Starts the portal onboarding of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="InvitationEmail">The address.</param>
/// <param name="Country">The country.</param>
public sealed record InviteSupplierOnboardingCommand(Guid SupplierId, string? InvitationEmail, string Country) : IRequest<SupplierPortalOnboardingDto>;
