// <copyright file="LogoutSupplierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Ends the current session.</summary>
/// <param name="Bearer">The session token.</param>
/// <param name="Client">The request origin.</param>
public sealed record LogoutSupplierCommand(string? Bearer, SupplierPortalClient Client) : IRequest<bool>;
