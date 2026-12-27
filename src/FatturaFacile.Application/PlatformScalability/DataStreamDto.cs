// <copyright file="DataStreamDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>A file written while it is sent.</summary>
/// <param name="FileName">The download name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="WriteAsync">Writes the content.</param>
public sealed record DataStreamDto(string FileName, string ContentType, Func<Stream, CancellationToken, Task<int>> WriteAsync);
