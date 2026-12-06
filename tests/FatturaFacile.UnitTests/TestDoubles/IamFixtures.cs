// <copyright file="IamFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builders shared by the identity and access unit tests.
/// </summary>
public static class IamFixtures
{
    public const string StrongPassword = "Str0ng-Passw0rd!";

    public static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    public static AccountInfo Account(Guid? id = null, bool active = true, bool confirmed = true, bool twoFactor = false, Guid? tenantId = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Email = "jane@example.test",
        Name = "Jane",
        Locale = "en",
        IsActive = active,
        EmailConfirmed = confirmed,
        TwoFactorEnabled = twoFactor,
        PreferredTenantId = tenantId,
    };
}
