// <copyright file="GetLoadingDockQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get loading dock.</summary>
/// <param name="Id">The id.</param>
public sealed record GetLoadingDockQuery(Guid Id) : IQuery<LoadingDockDto>;
