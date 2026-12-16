// <copyright file="GetAllocationRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Gets a run with its results.</summary>
/// <param name="Id">The run.</param>
public sealed record GetAllocationRunQuery(Guid Id) : IQuery<AllocationRunDto>;
