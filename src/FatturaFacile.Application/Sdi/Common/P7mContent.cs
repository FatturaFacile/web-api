// <copyright file="P7mContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// An opened FatturaPA file.
/// </summary>
/// <param name="Xml">The XML.</param>
/// <param name="SignatureVerified">Whether the signature verifies, <see langword="null"/> for a file that is not signed.</param>
public sealed record P7mContent(string Xml, bool? SignatureVerified);
