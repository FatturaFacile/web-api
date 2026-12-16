// <copyright file="GetCenterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Gets one center.</summary>
/// <param name="Id">The center.</param>
public sealed record GetCenterQuery(Guid Id) : IQuery<CenterDto>;
