// <copyright file="LoadUnitIdentity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The two identifiers of a load unit.
/// </summary>
/// <param name="Lpn">The license plate number, unique in the company.</param>
/// <param name="Sscc">The SSCC-18 (GS1 serial shipping container code).</param>
public sealed record LoadUnitIdentity(string Lpn, string Sscc);
