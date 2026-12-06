// <copyright file="ExpiredQualificationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The outcome of the expiry of the qualifications.
/// </summary>
/// <param name="Expired">The number of suppliers whose qualification expired.</param>
public sealed record ExpiredQualificationsDto(int Expired);
