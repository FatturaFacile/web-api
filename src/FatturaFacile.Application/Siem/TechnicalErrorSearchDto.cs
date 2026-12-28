// <copyright file="TechnicalErrorSearchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A page of errors with the trend series.</summary>
public sealed record TechnicalErrorSearchDto
{
    /// <summary>Gets the errors.</summary>
    public IReadOnlyList<TechnicalErrorDto> Errors { get; init; } = [];

    /// <summary>Gets the series.</summary>
    public IReadOnlyList<ErrorBucketDto> Series { get; init; } = [];
}
