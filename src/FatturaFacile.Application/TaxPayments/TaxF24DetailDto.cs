// <copyright file="TaxF24DetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A delegation with its open issues.</summary>
/// <param name="F24">The delegation.</param>
/// <param name="Issues">The issues.</param>
public sealed record TaxF24DetailDto(TaxF24Dto F24, IReadOnlyList<TaxF24IssueDto> Issues);
