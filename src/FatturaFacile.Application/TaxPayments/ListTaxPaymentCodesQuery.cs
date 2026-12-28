// <copyright file="ListTaxPaymentCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Searches the codici tributo.</summary>
/// <param name="Search">A part of the code.</param>
/// <param name="Section">Only this section.</param>
/// <param name="Group">Only this tax group.</param>
public sealed record ListTaxPaymentCodesQuery(string? Search, string? Section, string? Group) : IRequest<IReadOnlyList<TaxPaymentCodeDto>>;
