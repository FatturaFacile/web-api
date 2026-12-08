// <copyright file="ListEbillTransmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The transmission log.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListEbillTransmissionsQuery(GridRequest Grid, EbillTransmissionFilter Filter) : IQuery<GridResult<EbillTransmissionDto>>;
