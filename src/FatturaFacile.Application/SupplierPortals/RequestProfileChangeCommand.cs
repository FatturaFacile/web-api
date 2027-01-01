// <copyright file="RequestProfileChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A supplier asks for a change.</summary>
/// <param name="Bearer">The session token.</param>
/// <param name="Input">The values.</param>
/// <param name="Client">The request origin.</param>
public sealed record RequestProfileChangeCommand(string? Bearer, ProfileChangeInput Input, SupplierPortalClient Client) : IRequest<ProfileChangeDto>;
