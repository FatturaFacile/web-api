// <copyright file="GetSavedQueryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Reads one saved query.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetSavedQueryQuery(Guid Id) : IQuery<SavedQueryDto>;
