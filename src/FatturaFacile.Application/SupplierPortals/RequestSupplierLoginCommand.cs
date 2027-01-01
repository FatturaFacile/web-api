// <copyright file="RequestSupplierLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Mails a one-time sign-in code.</summary>
/// <param name="Email">The address.</param>
/// <param name="TenantId">The company, when known.</param>
public sealed record RequestSupplierLoginCommand(string Email, Guid? TenantId) : IRequest<LoginRequestedDto>;
