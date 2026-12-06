// <copyright file="GetCustomerDossierSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// Gets the customer 360 summary of a dossier ("GET /api/v1/sales-bounded-context/dossiers/{id}/summary").
/// </summary>
/// <param name="Id">The dossier.</param>
public sealed record GetCustomerDossierSummaryQuery(Guid Id) : IQuery<SbcCustomerDossierSummaryDto>;
