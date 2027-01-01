// <copyright file="ListRtiBillingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the billings.</summary>
public sealed record ListRtiBillingsQuery(RtiBillingFilter Filter, int Page, int PerPage) : IQuery<GridPagedResult<RtiBillingDto>>;
