// <copyright file="SelfInvoiceXmlFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The FatturaPA file of a self-invoice.</summary>
/// <param name="FileName">The name to download it as.</param>
/// <param name="Content">The bytes of the file.</param>
public sealed record SelfInvoiceXmlFileDto(string FileName, ReadOnlyMemory<byte> Content);
