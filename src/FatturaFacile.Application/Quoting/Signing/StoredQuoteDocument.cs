// <copyright file="StoredQuoteDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// A document of a quote that was written to the store.
/// </summary>
/// <param name="Path">The path in the store.</param>
/// <param name="Hash">The SHA-256 of the document, in hexadecimal.</param>
public sealed record StoredQuoteDocument(string Path, string Hash);
