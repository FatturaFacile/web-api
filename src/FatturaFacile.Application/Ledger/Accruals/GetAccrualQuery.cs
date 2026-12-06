// <copyright file="GetAccrualQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Reads one accrual or deferral (Laravel "AccrualController@show").
/// </summary>
/// <param name="Id">The accrual.</param>
public sealed record GetAccrualQuery(Guid Id) : IQuery<AccrualDto>;
