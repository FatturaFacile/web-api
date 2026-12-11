// <copyright file="GetReturnLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Gets the barcode and the shipping label payload of a customer return ("GET /api/v1/returns/customer-returns/{id}/label").
/// </summary>
/// <param name="Id">The customer return.</param>
public sealed record GetReturnLabelQuery(Guid Id) : IQuery<ReturnLabelDto>;
