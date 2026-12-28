// <copyright file="ListMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The movements, latest departure first.
/// </summary>
public sealed record ListMovementsQuery : IQuery<IReadOnlyList<NomadismMovementDto>>;
