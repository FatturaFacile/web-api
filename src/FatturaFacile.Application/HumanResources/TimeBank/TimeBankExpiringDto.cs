// <copyright file="TimeBankExpiringDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Minutes of credit that are about to expire.</summary>
/// <param name="Minutes">The minutes still unused.</param>
/// <param name="ExpiresOn">The last day they can be used.</param>
public sealed record TimeBankExpiringDto(int Minutes, DateOnly ExpiresOn);
