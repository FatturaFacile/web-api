// <copyright file="AcademyWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant of the Academy tests.
/// </summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="StudentEmail">A member.</param>
/// <param name="PeerEmail">Another member.</param>
public sealed record AcademyWorld(Guid TenantId, string OwnerEmail, string StudentEmail, string PeerEmail);
