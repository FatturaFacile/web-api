// <copyright file="DataSourcesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The datasets and the file formats.</summary>
/// <param name="Sources">The datasets.</param>
/// <param name="Formats">The formats.</param>
public sealed record DataSourcesDto(IReadOnlyList<DataSourceDto> Sources, IReadOnlyList<string> Formats);
