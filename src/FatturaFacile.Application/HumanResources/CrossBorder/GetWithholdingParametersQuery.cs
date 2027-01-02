// <copyright file="GetWithholdingParametersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>
/// Reads the cross-border withholding parameters of the jurisdiction of the company
/// ("GET /api/v1/hr/withholding-taxes"). The names of the values depend on the country.
/// </summary>
public sealed record GetWithholdingParametersQuery : IQuery<IReadOnlyDictionary<string, string>>;
