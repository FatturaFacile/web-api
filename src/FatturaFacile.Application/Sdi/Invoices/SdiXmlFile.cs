// <copyright file="SdiXmlFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// A downloadable FatturaPA file.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="Xml">The content.</param>
public sealed record SdiXmlFile(string FileName, string Xml);
