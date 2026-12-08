// <copyright file="GetTaxEnasarcoStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The ENASARCO status of a year towards one principal.
/// </summary>
/// <param name="ContactId">The principal.</param>
/// <param name="Year">The year.</param>
public sealed record GetTaxEnasarcoStatusQuery(Guid? ContactId, int? Year) : IQuery<TaxEnasarcoStatusDto>;
