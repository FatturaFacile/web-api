// <copyright file="TaxF24ValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The outcome of a validation.</summary>
/// <param name="F24">The delegation.</param>
/// <param name="Issues">The issues.</param>
/// <param name="Valid">Whether no check failed.</param>
public sealed record TaxF24ValidationDto(TaxF24Dto F24, IReadOnlyList<TaxF24IssueDto> Issues, bool Valid);
