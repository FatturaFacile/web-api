// <copyright file="GetRmaLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Gets the printable return label of a return, with the scannable RMA barcode ("GET /api/v1/rma-engine/rmas/{id}/label").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetRmaLabelQuery(Guid Id) : IQuery<string>;
