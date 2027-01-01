// <copyright file="GetDockLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dock lookups.</summary>
public sealed record GetDockLookupsQuery : IQuery<DockLookupsDto>;
