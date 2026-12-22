// <copyright file="GetSelfInvoiceXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Gets the FatturaPA file of a self-invoice.</summary>
/// <param name="Id">The self-invoice.</param>
public sealed record GetSelfInvoiceXmlQuery(Guid Id) : IQuery<SelfInvoiceXmlFileDto>;
