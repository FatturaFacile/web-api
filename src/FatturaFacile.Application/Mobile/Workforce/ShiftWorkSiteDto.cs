// <copyright file="ShiftWorkSiteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// The work site of a shift (Laravel "workSite:id,name").
/// </summary>
/// <param name="Id">The work site.</param>
/// <param name="Name">The name.</param>
public sealed record ShiftWorkSiteDto(Guid Id, string Name);
