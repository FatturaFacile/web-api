// <copyright file="WarrantyValidityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Whether a warranty covers a claim on a date (Laravel "WarrantyService::validity").
/// </summary>
/// <param name="Valid">Whether the warranty covers the date.</param>
/// <param name="Reason">Why it does not: "void", "not_started" or "expired".</param>
/// <param name="CheckedOn">The date checked.</param>
/// <param name="DaysLeft">The days left until the end of the warranty, 0 when it is not valid.</param>
public sealed record WarrantyValidityDto(bool Valid, string? Reason, DateOnly CheckedOn, int DaysLeft);
