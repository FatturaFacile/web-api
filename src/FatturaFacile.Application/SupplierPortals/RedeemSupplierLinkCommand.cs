// <copyright file="RedeemSupplierLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Exchanges an access link for a session.</summary>
/// <param name="Token">The link token.</param>
/// <param name="Client">The request origin.</param>
public sealed record RedeemSupplierLinkCommand(string Token, SupplierPortalClient Client) : IRequest<SupplierPortalSessionDto>;
