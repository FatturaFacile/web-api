// <copyright file="SddExpiryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>The outcome of an expiry run.</summary>
/// <param name="Expired">The number of mandates expired.</param>
public sealed record SddExpiryDto(int Expired);
