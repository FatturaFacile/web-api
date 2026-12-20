// <copyright file="PreservationTimestampReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The answer of a time stamp authority.</summary>
/// <param name="Token">The time stamp token (DER), in base 64.</param>
/// <param name="StampedAt">The time the authority stamped, in UTC.</param>
public sealed record PreservationTimestampReceipt(string Token, DateTime StampedAt);
