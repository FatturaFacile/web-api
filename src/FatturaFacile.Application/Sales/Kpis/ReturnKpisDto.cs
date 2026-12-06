// <copyright file="ReturnKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// The returns dated in the period.
/// </summary>
/// <param name="Opened">The number of returns.</param>
/// <param name="Credited">The number of returns that were credited.</param>
public sealed record ReturnKpisDto(int Opened, int Credited);
