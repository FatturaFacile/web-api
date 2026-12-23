// <copyright file="GetSelfInvoiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Gets a self-invoice with its file, its lines and its history.</summary>
/// <param name="Id">The self-invoice.</param>
public sealed record GetSelfInvoiceQuery(Guid Id) : IQuery<SelfInvoiceDto>;
