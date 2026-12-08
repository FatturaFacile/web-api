// <copyright file="FiscalDocumentFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// A generated fiscal document.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="Xml">The content.</param>
public sealed record FiscalDocumentFile(string FileName, string Xml);
