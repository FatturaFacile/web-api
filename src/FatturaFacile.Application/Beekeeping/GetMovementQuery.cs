// <copyright file="GetMovementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// One movement.
/// </summary>
/// <param name="Id">The movement.</param>
public sealed record GetMovementQuery(Guid Id) : IQuery<NomadismMovementDto>;
