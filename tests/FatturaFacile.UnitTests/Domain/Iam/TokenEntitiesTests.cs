// <copyright file="TokenEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class TokenEntitiesTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void PasswordResetToken_TracksExpiryUsageAndOrigin()
    {
        var userId = Guid.NewGuid();
        var token = new PasswordResetToken(userId, "hash", Now.AddHours(1));

        Assert.Equal(userId, token.UserId);
        Assert.Equal("hash", token.TokenHash);
        Assert.False(token.IsUsed());
        Assert.False(token.IsExpired(Now));
        Assert.True(token.IsExpired(Now.AddHours(1)));

        token.RecordOrigin(" 10.0.0.1 ", " agent ");
        Assert.Equal("10.0.0.1", token.CreatedIp);
        Assert.Equal("agent", token.CreatedUserAgent);
        token.RecordOrigin(" ", null);
        Assert.Null(token.CreatedIp);
        Assert.Null(token.CreatedUserAgent);

        token.MarkUsed(Now);
        Assert.True(token.IsUsed());
        Assert.Equal(Now, token.UsedAt);
    }

    [Fact]
    public void PasswordResetToken_RejectsMissingArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new PasswordResetToken(Guid.Empty, "hash", Now));
        _ = Assert.Throws<ArgumentException>(() => new PasswordResetToken(Guid.NewGuid(), " ", Now));
    }

    [Fact]
    public void EmailVerificationToken_TracksExpiryAndUsage()
    {
        var token = new EmailVerificationToken(Guid.NewGuid(), "hash", Now.AddDays(1));

        Assert.False(token.IsUsed());
        Assert.False(token.IsExpired(Now));
        Assert.True(token.IsExpired(Now.AddDays(2)));
        token.MarkUsed(Now);
        Assert.True(token.IsUsed());
        Assert.Equal("hash", token.TokenHash);
    }

    [Fact]
    public void EmailVerificationToken_RejectsMissingArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new EmailVerificationToken(Guid.Empty, "hash", Now));
        _ = Assert.Throws<ArgumentException>(() => new EmailVerificationToken(Guid.NewGuid(), string.Empty, Now));
    }

    [Fact]
    public void PasswordHistoryEntry_KeepsTheHash()
    {
        var userId = Guid.NewGuid();
        var entry = new PasswordHistoryEntry(userId, "hash");

        Assert.Equal(userId, entry.UserId);
        Assert.Equal("hash", entry.PasswordHash);
        _ = Assert.Throws<ArgumentException>(() => new PasswordHistoryEntry(Guid.Empty, "hash"));
        _ = Assert.Throws<ArgumentException>(() => new PasswordHistoryEntry(userId, " "));
    }

    [Fact]
    public void TrustedDevice_DescribesTruncatesAndExpires()
    {
        var userId = Guid.NewGuid();
        var device = new TrustedDevice(userId, "hash", Now.AddDays(30));

        device.Describe(new string('x', TrustedDevice.LabelMaxLength + 20), " 10.0.0.1 ");
        Assert.Equal(TrustedDevice.LabelMaxLength, device.Label!.Length);
        Assert.Equal("10.0.0.1", device.IpAddress);

        device.Describe(" Laptop ", null);
        Assert.Equal("Laptop", device.Label);
        Assert.Null(device.IpAddress);

        device.Describe(" ", string.Empty);
        Assert.Null(device.Label);
        Assert.Null(device.IpAddress);

        device.Touch(Now);
        Assert.Equal(Now, device.LastUsedAt);
        Assert.True(device.IsValid(Now));
        Assert.False(device.IsValid(Now.AddDays(30)));
        Assert.Equal(userId, device.UserId);
        Assert.Equal("hash", device.TokenHash);
    }

    [Fact]
    public void TrustedDevice_RejectsMissingArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new TrustedDevice(Guid.Empty, "hash", Now));
        _ = Assert.Throws<ArgumentException>(() => new TrustedDevice(Guid.NewGuid(), " ", Now));
    }
}
