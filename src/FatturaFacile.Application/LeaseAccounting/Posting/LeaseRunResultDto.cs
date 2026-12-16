// <copyright file="LeaseRunResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>The outcome of the posting run for one lease.</summary>
/// <param name="ContractId">The lease.</param>
/// <param name="Number">Its number.</param>
/// <param name="PostedPeriods">The periods posted by this run.</param>
/// <param name="Error">Why the run stopped, if it did.</param>
public sealed record LeaseRunResultDto(Guid ContractId, string Number, int PostedPeriods, string? Error);
