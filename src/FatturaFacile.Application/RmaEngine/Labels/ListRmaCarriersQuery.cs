// <copyright file="ListRmaCarriersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Lists the carriers that can book a prepaid return label ("GET /api/v1/rma-engine/carriers").
/// </summary>
public sealed record ListRmaCarriersQuery : IQuery<IReadOnlyList<RmaCarrierDto>>;
