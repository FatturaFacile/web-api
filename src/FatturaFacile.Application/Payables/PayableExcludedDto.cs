// <copyright file="PayableExcludedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A due invoice left out of a batch preview.
/// </summary>
/// <param name="ItemId">The open item.</param>
/// <param name="Reason">"disputed", "in_batch" or "blocked".</param>
public sealed record PayableExcludedDto(Guid ItemId, string Reason);
