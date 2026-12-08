// <copyright file="EbillViolation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// One datum an eBill payload lacks.
/// </summary>
/// <param name="Code">The reason code.</param>
/// <param name="Field">The field.</param>
public sealed record EbillViolation(string Code, string Field);
