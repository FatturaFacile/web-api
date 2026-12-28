// <copyright file="GetApiaryMapQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The pins, foraging circles and overlaps of the active apiaries.
/// </summary>
public sealed record GetApiaryMapQuery : IQuery<ApiaryMapDto>;
