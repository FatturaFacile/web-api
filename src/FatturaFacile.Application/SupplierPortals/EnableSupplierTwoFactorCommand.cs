// <copyright file="EnableSupplierTwoFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Turns the second factor on.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Method">"totp" or "email".</param>
/// <param name="Code">A code of the factor.</param>
/// <param name="Client">The caller.</param>
public sealed record EnableSupplierTwoFactorCommand(string? Bearer, string? Method, string? Code, SupplierPortalClient Client) : IRequest<PortalUserDto>;
