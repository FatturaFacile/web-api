// <copyright file="GetSwissVatReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Shows a Swiss VAT return ("GET /api/v1/swiss-vat/returns/{id}").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetSwissVatReturnQuery(Guid Id) : IQuery<SwissVatDeclarationDto>;
