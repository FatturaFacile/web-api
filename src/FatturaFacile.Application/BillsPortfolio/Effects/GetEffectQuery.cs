// <copyright file="GetEffectQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Reads an effect with its allocations, audit trail and renewals.</summary>
/// <param name="Id">The effect.</param>
public sealed record GetEffectQuery(Guid Id) : IQuery<EffectDto>;
