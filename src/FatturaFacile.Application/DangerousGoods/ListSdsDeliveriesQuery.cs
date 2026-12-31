// <copyright file="ListSdsDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Pages the delivery ledger.</summary>
/// <param name="Filter">The Filter.</param>
/// <param name="Page">The Page.</param>
/// <param name="PerPage">The PerPage.</param>
public sealed record ListSdsDeliveriesQuery(SdsLedgerFilter Filter, int? Page, int? PerPage) : IQuery<GridPagedResult<SdsDeliveryDto>>;
