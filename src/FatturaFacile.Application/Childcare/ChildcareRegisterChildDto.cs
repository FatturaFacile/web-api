// <copyright file="ChildcareRegisterChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The month of one child.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="Name">Last and first name.</param>
/// <param name="PresentDays">The days attended.</param>
/// <param name="Days">The recorded days, keyed by date (yyyy-MM-dd).</param>
public sealed record ChildcareRegisterChildDto(Guid ChildId, string ReferenceCode, string Name, int PresentDays, IReadOnlyDictionary<string, ChildcareRegisterDayDto> Days);
