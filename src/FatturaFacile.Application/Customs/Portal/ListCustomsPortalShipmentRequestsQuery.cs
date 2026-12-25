// <copyright file="ListCustomsPortalShipmentRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using MediatR;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Lists the latest shipment requests of the customer of a magic link.</summary>
/// <param name="Token">The secret of the link.</param>
public sealed record ListCustomsPortalShipmentRequestsQuery(string Token) : IRequest<IReadOnlyList<CustomsShipmentRequestDto>>;
