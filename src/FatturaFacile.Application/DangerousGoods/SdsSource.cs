// <copyright file="SdsSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The business document that caused a safety data sheet to be sent.</summary>
/// <param name="Type">The document type, "ddt" or "invoice".</param>
/// <param name="Id">The document identifier.</param>
public sealed record SdsSource(string Type, Guid Id);
