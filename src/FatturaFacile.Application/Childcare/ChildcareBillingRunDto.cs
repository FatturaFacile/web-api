// <copyright file="ChildcareBillingRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The result of a monthly billing run.</summary>
/// <param name="Period">The month.</param>
/// <param name="Billed">The children billed.</param>
/// <param name="Skipped">The children left out with the reason.</param>
public sealed record ChildcareBillingRunDto(string Period, IReadOnlyList<ChildcareBilledChildDto> Billed, IReadOnlyList<ChildcareSkippedChildDto> Skipped);
