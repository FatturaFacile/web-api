// <copyright file="PreviewRenewalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Computes the figures of a renewal without changing anything.</summary>
/// <param name="Terms">The terms.</param>
public sealed record PreviewRenewalQuery(RenewEffectCommand Terms) : IQuery<RenewalFiguresDto>;
