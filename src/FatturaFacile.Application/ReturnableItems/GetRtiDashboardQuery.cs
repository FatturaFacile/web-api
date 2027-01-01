// <copyright file="GetRtiDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The figures of the module.</summary>
public sealed record GetRtiDashboardQuery : IQuery<RtiDashboardDto>;
