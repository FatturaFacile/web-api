// <copyright file="SignableDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A document ready to be signed.</summary>
/// <param name="Content">The bytes of the document.</param>
/// <param name="Title">The title of the document.</param>
/// <param name="Amount">The amount of the document, which chooses the tier the policy requires.</param>
/// <param name="Currency">The currency of the amount.</param>
/// <param name="Format">The format: pades, cades or xades.</param>
/// <param name="FileName">The name of the file.</param>
public sealed record SignableDocument(ReadOnlyMemory<byte> Content, string Title, decimal? Amount, string? Currency, string Format, string FileName);
