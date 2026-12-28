// <copyright file="GetBeekeepingLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The enumerations and statutory parameters of the module.
/// </summary>
public sealed record GetBeekeepingLookupsQuery : IQuery<BeekeepingLookupsDto>;
