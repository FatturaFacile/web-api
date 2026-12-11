// <copyright file="SeededBin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A bin the tests stored together with the zone it hangs under.
/// </summary>
/// <param name="Bin">The bin.</param>
/// <param name="Zone">The zone.</param>
public sealed record SeededBin(Guid Bin, Guid Zone);
