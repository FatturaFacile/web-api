// <copyright file="SignatureUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A file uploaded to be signed.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The bytes of the file.</param>
public sealed record SignatureUpload(string FileName, ReadOnlyMemory<byte> Content);
