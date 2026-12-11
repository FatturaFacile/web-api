// <copyright file="ReturnsSummaryAgeingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// The open returns of an age bucket.
/// </summary>
/// <param name="Bucket">The bucket ("0_7", "8_30", "31_60" or "over_60" days since the request).</param>
/// <param name="Count">The open returns.</param>
public sealed record ReturnsSummaryAgeingDto(string Bucket, int Count);
