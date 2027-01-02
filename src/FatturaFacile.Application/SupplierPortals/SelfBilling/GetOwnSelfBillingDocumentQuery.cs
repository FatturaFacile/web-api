// <copyright file="GetOwnSelfBillingDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>One issued document of the signed-in supplier.</summary>
/// <param name="Token">The token.</param>
/// <param name="Id">The id.</param>
public sealed record GetOwnSelfBillingDocumentQuery(string? Token, Guid Id) : IRequest<PortalSelfBillingDocumentDto>;
