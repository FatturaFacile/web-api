// <copyright file="ListOwnSelfBillingDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The documents issued on behalf of the signed-in supplier.</summary>
/// <param name="Token">The token.</param>
public sealed record ListOwnSelfBillingDocumentsQuery(string? Token) : IRequest<IReadOnlyList<PortalSelfBillingDocumentDto>>;
