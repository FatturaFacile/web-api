// <copyright file="QualityEightDNcrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>A non-conformity investigated by an 8D report.</summary>
/// <param name="Id">The NCR.</param>
/// <param name="Number">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="Severity">The severity.</param>
/// <param name="Status">The NCR status.</param>
public sealed record QualityEightDNcrDto(Guid Id, string Number, string Title, string Severity, string Status);
