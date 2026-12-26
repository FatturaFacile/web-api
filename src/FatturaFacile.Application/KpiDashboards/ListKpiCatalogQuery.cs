// <copyright file="ListKpiCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Lists the indicators a widget can show.</summary>
public sealed record ListKpiCatalogQuery : IRequest<IReadOnlyList<KpiCatalogEntryDto>>;
