// <copyright file="LoadUnitLabelTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The translated captions of a load unit label.
/// </summary>
/// <param name="Container">The container caption.</param>
/// <param name="Location">The location caption.</param>
/// <param name="GrossWeight">The gross weight caption.</param>
/// <param name="Seal">The seal caption.</param>
public sealed record LoadUnitLabelTexts(string Container, string Location, string GrossWeight, string Seal);
