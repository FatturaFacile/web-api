// <copyright file="TaxF24IssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A failed check; the text is "TAXPAY.ISSUE.&lt;code&gt;".</summary>
/// <param name="Path">The request path of the field.</param>
/// <param name="Code">The code.</param>
/// <param name="Params">The placeholder values.</param>
public sealed record TaxF24IssueDto(string Path, string Code, IReadOnlyDictionary<string, string> Params);
