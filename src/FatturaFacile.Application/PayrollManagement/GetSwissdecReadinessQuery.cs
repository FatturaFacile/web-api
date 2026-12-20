// <copyright file="GetSwissdecReadinessQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks whether the data of a year is complete enough for the salary declaration.</summary>
/// <param name="Year">The year.</param>
/// <param name="Version">The version of the declaration (the default one when it is not sent).</param>
public sealed record GetSwissdecReadinessQuery(int? Year, string? Version) : IQuery<SwissdecReadinessDto>;
