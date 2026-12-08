// <copyright file="TenantSecurityPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class TenantSecurityPolicyTests
{
    [Fact]
    public void NewPolicy_ExposesTheDefaults()
    {
        var policy = new TenantSecurityPolicy();

        Assert.Equal(SecurityPolicyValues.Default.PasswordMinLength, policy.Values.PasswordMinLength);
        Assert.Equal(SecurityPolicyValues.Default.LockoutMinutes, policy.Values.LockoutMinutes);
        Assert.Null(policy.TenantId);
    }

    [Fact]
    public void Apply_CopiesEveryValueAndDeduplicatesLists()
    {
        var tenant = Guid.NewGuid();
        var values = new SecurityPolicyValues
        {
            PasswordMinLength = 14,
            PasswordRequireMixedCase = false,
            PasswordRequireNumbers = false,
            PasswordRequireSymbols = false,
            PasswordHistoryCount = 5,
            PasswordMaxAgeDays = 90,
            PasswordCheckBreached = true,
            LockoutMaxAttempts = 5,
            LockoutMinutes = 30,
            LockoutBackoff = true,
            LockoutMaxMinutes = 60,
            SessionIdleTimeoutMinutes = 20,
            MaxConcurrentSessions = 3,
            SessionAbsoluteTimeoutHours = 12,
            TwoFactorRoles = ["admin", "admin", "owner"],
            AllowedMfaMethods = ["totp", "totp"],
            MfaGracePeriodHours = 24,
            AllowedCountriesIso = ["CH", "CH", "IT"],
            AllowedIpCidrs = ["10.0.0.0/8", "10.0.0.0/8"],
            SsoOnly = true,
        };
        var policy = new TenantSecurityPolicy();

        policy.AssignTenant(tenant);
        policy.Apply(values);
        var read = policy.Values;

        Assert.Equal(tenant, policy.TenantId);
        Assert.Equal(14, read.PasswordMinLength);
        Assert.False(read.PasswordRequireMixedCase);
        Assert.False(read.PasswordRequireNumbers);
        Assert.False(read.PasswordRequireSymbols);
        Assert.Equal(5, read.PasswordHistoryCount);
        Assert.Equal(90, read.PasswordMaxAgeDays);
        Assert.True(read.PasswordCheckBreached);
        Assert.Equal(5, read.LockoutMaxAttempts);
        Assert.Equal(30, read.LockoutMinutes);
        Assert.True(read.LockoutBackoff);
        Assert.Equal(60, read.LockoutMaxMinutes);
        Assert.Equal(20, read.SessionIdleTimeoutMinutes);
        Assert.Equal(3, read.MaxConcurrentSessions);
        Assert.Equal(12, read.SessionAbsoluteTimeoutHours);
        Assert.Equal(["admin", "owner"], read.TwoFactorRoles);
        Assert.Equal(["totp"], read.AllowedMfaMethods);
        Assert.Equal(24, read.MfaGracePeriodHours);
        Assert.Equal(["CH", "IT"], read.AllowedCountriesIso);
        Assert.Equal(["10.0.0.0/8"], read.AllowedIpCidrs);
        Assert.True(read.SsoOnly);
        Assert.Equal(policy.TwoFactorRoles, read.TwoFactorRoles);
        Assert.Equal(policy.AllowedMfaMethods, read.AllowedMfaMethods);
        Assert.Equal(policy.AllowedCountriesIso, read.AllowedCountriesIso);
        Assert.Equal(policy.AllowedIpCidrs, read.AllowedIpCidrs);
    }

    [Fact]
    public void Apply_RejectsNull()
        => _ = Assert.Throws<ArgumentNullException>(() => new TenantSecurityPolicy().Apply(null!));

    [Fact]
    public void Apply_OfItsOwnValuesKeepsTheLists()
    {
        var policy = new TenantSecurityPolicy();
        policy.Apply(policy.Values with { AllowedIpCidrs = ["10.0.0.0/8"] });

        policy.Apply(policy.Values);

        Assert.Equal(["10.0.0.0/8"], policy.AllowedIpCidrs);
    }
}
