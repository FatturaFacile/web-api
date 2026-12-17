// <copyright file="GetMesBoardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The operator board of a work center.</summary>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="OperatorId">The operator whose phases are wanted, or nothing for all.</param>
public sealed record GetMesBoardQuery(string? WorkCenterId, string? OperatorId) : IQuery<MesBoardDto>;
