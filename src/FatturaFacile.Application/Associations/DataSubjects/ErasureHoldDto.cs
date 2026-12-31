// <copyright file="ErasureHoldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Records that keep the identity of a person, and why.</summary>
/// <param name="Record">The kind of record.</param>
/// <param name="Count">The number of records.</param>
/// <param name="Reason">still_in_use, retention_period_not_configured or legal_retention.</param>
/// <param name="Until">The last day of the retention, when known.</param>
public sealed record ErasureHoldDto(string Record, int Count, string Reason, DateOnly? Until);
