// <copyright file="SeededAruba.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A row seeded for the Aruba tests.</summary>
/// <param name="Id">The identifier of the row.</param>
/// <param name="ArubaId">The identifier of the file at Aruba.</param>
public sealed record SeededAruba(Guid Id, string ArubaId);
