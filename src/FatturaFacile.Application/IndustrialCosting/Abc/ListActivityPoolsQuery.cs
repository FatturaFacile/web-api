// <copyright file="ListActivityPoolsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Lists the activity pools by code.</summary>
public sealed record ListActivityPoolsQuery : IQuery<IReadOnlyList<ActivityPoolDto>>;
