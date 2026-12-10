// <copyright file="QuoteSignatureVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Whether a quote is still exactly as the customer signed it.
/// </summary>
/// <param name="Valid">True when the stored hash matches the hash of the quote now.</param>
/// <param name="ExpectedHash">The hash stored at signature.</param>
/// <param name="ActualHash">The hash of the quote now.</param>
public sealed record QuoteSignatureVerificationDto(bool Valid, string? ExpectedHash, string ActualHash);
