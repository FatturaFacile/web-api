// <copyright file="AgreementContractFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A signed contract file, uploaded or downloaded.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The content.</param>
public sealed record AgreementContractFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
