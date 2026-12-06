// <copyright file="GetBlanketAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Gets a blanket agreement with its customer name, its lines and its consumption ("GET /api/v1/blanket-agreements/{id}").
/// </summary>
/// <param name="Id">The agreement identifier.</param>
public sealed record GetBlanketAgreementQuery(Guid Id) : IQuery<BlanketAgreementDto>;
