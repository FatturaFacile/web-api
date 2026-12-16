// <copyright file="GetDepreciationRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Reads a depreciation run.</summary>
/// <param name="Id">The run.</param>
public sealed record GetDepreciationRunQuery(Guid Id) : IQuery<DepreciationRunDto>;
