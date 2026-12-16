// <copyright file="ListClassesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Classes;

/// <summary>Lists the operational asset classes by code (at most 500).</summary>
public sealed record ListClassesQuery : IQuery<IReadOnlyList<AssetClassDto>>;
