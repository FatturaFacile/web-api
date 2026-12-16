// <copyright file="GetBabMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Gets the BAB sheet of a run.</summary>
/// <param name="Id">The run.</param>
public sealed record GetBabMatrixQuery(Guid Id) : IQuery<BabMatrixDto>;
