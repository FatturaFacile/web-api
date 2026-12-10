// <copyright file="CpqSignatureEnvelopeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A signature envelope of a quote.
/// </summary>
/// <param name="Id">The envelope.</param>
/// <param name="Level">The signature level.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Status">The status.</param>
/// <param name="SignerName">The signer.</param>
/// <param name="SignedAt">The time of the signature.</param>
/// <param name="DocumentHash">The hash of the signed document.</param>
public sealed record CpqSignatureEnvelopeDto(Guid Id, string Level, string Provider, string Status, string SignerName, DateTime? SignedAt, string? DocumentHash);
