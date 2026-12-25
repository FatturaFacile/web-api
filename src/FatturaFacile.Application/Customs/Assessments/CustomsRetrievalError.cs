// <copyright file="CustomsRetrievalError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>A decision that a retrieval run could not archive.</summary>
/// <param name="Reference">The decision, <see langword="null"/> when the channel could not be read.</param>
/// <param name="Error">What went wrong.</param>
public sealed record CustomsRetrievalError(string? Reference, string Error);
