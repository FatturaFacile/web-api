// <copyright file="XmlSchemaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// A schema the preflight check knows.
/// </summary>
/// <param name="Schema">The identifier.</param>
/// <param name="Version">The version label.</param>
public sealed record XmlSchemaDto(string Schema, string Version);
