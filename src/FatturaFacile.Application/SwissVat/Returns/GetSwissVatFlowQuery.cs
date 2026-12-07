// <copyright file="GetSwissVatFlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Shows the filing flow of a return ("GET /api/v1/swiss-vat/returns/{id}/flow").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetSwissVatFlowQuery(Guid Id) : IQuery<SwissVatFlowDto>;
