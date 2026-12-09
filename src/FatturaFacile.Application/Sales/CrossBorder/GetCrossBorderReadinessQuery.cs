// <copyright file="GetCrossBorderReadinessQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Tells what an invoice lacks to cross a border.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GetCrossBorderReadinessQuery(Guid InvoiceId) : IQuery<CrossBorderReadinessDto>;
