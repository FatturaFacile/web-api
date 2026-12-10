// <copyright file="ClmModuleTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The linked records of a contract that belong to one module, summed. The amounts are decimal strings with four decimals.
/// </summary>
/// <param name="Count">The number of linked records.</param>
/// <param name="Committed">The committed amount.</param>
/// <param name="Consumed">The consumed amount.</param>
public sealed record ClmModuleTotalsDto(int Count, string Committed, string Consumed);
