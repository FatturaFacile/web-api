// <copyright file="SeededAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An account seeded for the authentication flow tests.
/// </summary>
/// <param name="Id">The user id.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record SeededAccount(Guid Id, string Email);
