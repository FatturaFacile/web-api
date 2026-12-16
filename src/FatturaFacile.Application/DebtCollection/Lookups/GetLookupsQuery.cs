// <copyright file="GetLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Lookups;

/// <summary>Gets the option lists of the dunning module.</summary>
public sealed record GetLookupsQuery : IQuery<LookupsDto>;
