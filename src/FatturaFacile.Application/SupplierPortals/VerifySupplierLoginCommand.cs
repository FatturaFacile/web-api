// <copyright file="VerifySupplierLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Signs in with a mailed code, or with a link token.</summary>
/// <param name="Email">The address.</param>
/// <param name="Code">The code.</param>
/// <param name="Token">The link token.</param>
/// <param name="Client">The request origin.</param>
public sealed record VerifySupplierLoginCommand(string? Email, string? Code, string? Token, SupplierPortalClient Client) : IRequest<SupplierPortalSessionDto>;
