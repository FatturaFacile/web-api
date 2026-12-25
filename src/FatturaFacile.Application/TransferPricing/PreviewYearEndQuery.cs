// <copyright file="PreviewYearEndQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Computes the year-end adjustment of an agreement without creating anything.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Input">The input.</param>
public sealed record PreviewYearEndQuery(Guid AgreementId, YearEndInput Input) : IQuery<CorridorIndicatorDto>;
