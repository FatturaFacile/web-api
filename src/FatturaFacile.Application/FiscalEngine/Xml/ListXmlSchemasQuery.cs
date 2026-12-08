// <copyright file="ListXmlSchemasQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Lists the schemas the preflight check knows.
/// </summary>
public sealed record ListXmlSchemasQuery : IQuery<IReadOnlyList<XmlSchemaDto>>;
