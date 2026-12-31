// <copyright file="GetCarrierPassQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get carrier pass.</summary>
/// <param name="Token">The token.</param>
public sealed record GetCarrierPassQuery(string Token) : IQuery<DockAccessPassDto>;
