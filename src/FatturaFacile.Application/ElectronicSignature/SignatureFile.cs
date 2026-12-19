// <copyright file="SignatureFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A file that is downloaded.</summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The name of the file.</param>
public sealed record SignatureFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
