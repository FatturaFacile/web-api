// <copyright file="AssociationsDeskSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The identifiers of the seeded donations, credential and application.</summary>
/// <param name="Base">The course seed.</param>
/// <param name="DonorId">A donor.</param>
/// <param name="AccountId">A revenue account.</param>
/// <param name="CredentialId">A badge of the adult.</param>
/// <param name="ApplicationId">A submitted application.</param>
public sealed record AssociationsDeskSeed(AssociationsCourseSeed Base, Guid DonorId, Guid AccountId, Guid CredentialId, Guid ApplicationId);
