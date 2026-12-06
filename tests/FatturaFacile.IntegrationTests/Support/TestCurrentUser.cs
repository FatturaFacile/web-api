// <copyright file="TestCurrentUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Mutable <see cref="ICurrentUserService"/> of the persistence tests.
/// </summary>
public sealed class TestCurrentUser : ICurrentUserService
{
    public Guid? UserId { get; set; }

    public bool IsAuthenticated => UserId is not null;

    public string? Email { get; set; }

    public bool IsPlatformAdmin { get; set; }

    public string? Locale { get; set; }
}
