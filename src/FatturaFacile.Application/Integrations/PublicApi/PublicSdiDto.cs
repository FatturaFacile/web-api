// <copyright file="PublicSdiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>The SDI transmission of a document.</summary>
/// <param name="Status">The status.</param>
/// <param name="Identifier">The SDI identifier.</param>
/// <param name="FileName">The file name.</param>
/// <param name="TransmittedAt">The transmission moment.</param>
public sealed record PublicSdiDto(string Status, string? Identifier, string? FileName, DateTime? TransmittedAt);
