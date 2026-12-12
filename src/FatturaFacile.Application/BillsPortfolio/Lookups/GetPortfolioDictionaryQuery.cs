// <copyright file="GetPortfolioDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>Reads the dictionary of the module.</summary>
public sealed record GetPortfolioDictionaryQuery : IQuery<PortfolioDictionaryDto>;
