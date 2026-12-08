// <copyright file="GetItalianVatPlafondMonitorQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Monitors the declarations of intent received in a year.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="AsOf">The date of the statuses; today when not given.</param>
public sealed record GetItalianVatPlafondMonitorQuery(int? Year, DateOnly? AsOf) : IQuery<ItalianVatPlafondMonitorDto>;
