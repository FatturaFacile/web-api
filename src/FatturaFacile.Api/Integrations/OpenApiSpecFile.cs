// <copyright file="OpenApiSpecFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Api.Integrations;

/// <summary>A rendered OpenAPI document.</summary>
/// <param name="Content">The document.</param>
/// <param name="ETag">The strong entity tag of the content.</param>
[SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Written to the response as is.")]
public sealed record OpenApiSpecFile(byte[] Content, string ETag);
