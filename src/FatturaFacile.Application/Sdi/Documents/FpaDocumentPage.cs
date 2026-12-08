// <copyright file="FpaDocumentPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// A page of envelopes with the counters.
/// </summary>
/// <param name="Page">The page.</param>
/// <param name="Kpi">The counters.</param>
public sealed record FpaDocumentPage(GridPagedResult<FpaDocumentDto> Page, FpaKpiDto Kpi);
