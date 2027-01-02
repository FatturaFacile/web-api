// <copyright file="BeginSupplierTwoFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Starts the setup of a second factor.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Method">"totp" or "email".</param>
public sealed record BeginSupplierTwoFactorCommand(string? Bearer, string? Method) : IRequest<SupplierTwoFactorSetupDto>;
