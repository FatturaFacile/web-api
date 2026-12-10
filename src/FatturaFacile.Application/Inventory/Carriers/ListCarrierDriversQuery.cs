// <copyright file="ListCarrierDriversQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Lists the carrier drivers with the credential keys they read (never values), the label formats they print and whether they can
/// quote rates or cancel a shipment with the carrier.
/// </summary>
public sealed record ListCarrierDriversQuery : IQuery<IReadOnlyList<CarrierDriverDefinition>>;
