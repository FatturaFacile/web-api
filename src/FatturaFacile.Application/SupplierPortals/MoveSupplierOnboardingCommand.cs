// <copyright file="MoveSupplierOnboardingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Acts on a portal onboarding.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Action">approve, reject, block, request-documents, start-review or portal-access.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Notes">The notes.</param>
public sealed record MoveSupplierOnboardingCommand(Guid Id, string Action, string? Reason, string? Notes) : IRequest<SupplierPortalOnboardingDto>;
