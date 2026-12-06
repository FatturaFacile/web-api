// <copyright file="UserSessionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class UserSessionTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("session", true)]
    [InlineData("token", true)]
    [InlineData("Session", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void SessionKinds_ValidatesTheKnownKinds(string? kind, bool expected)
        => Assert.Equal(expected, SessionKinds.IsValid(kind));

    [Fact]
    public void Constructor_StartsActiveWithDefaults()
    {
        var userId = Guid.NewGuid();

        var session = new UserSession(userId, SessionKinds.Token, Now);

        Assert.Equal(userId, session.UserId);
        Assert.Equal(SessionKinds.Token, session.Kind);
        Assert.Equal(Now, session.StartedAt);
        Assert.Equal(Now, session.LastActivityAt);
        Assert.Equal("password", session.AuthMethod);
        Assert.False(session.IsRevoked);
    }

    [Fact]
    public void Constructor_RejectsAnEmptyUserOrUnknownKind()
    {
        _ = Assert.Throws<ArgumentException>(() => new UserSession(Guid.Empty, SessionKinds.Session, Now));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new UserSession(Guid.NewGuid(), "cookie", Now));
    }

    [Fact]
    public void Describe_TrimsValuesAndAttachTenantTouchAndRevokeWork()
    {
        var session = new UserSession(Guid.NewGuid(), SessionKinds.Session, Now);
        var tenant = Guid.NewGuid();

        session.Describe(" sso ", " 10.0.0.1 ", " agent ");
        session.AttachTenant(tenant);
        session.Touch(Now.AddMinutes(5));
        session.Revoke(Now.AddMinutes(6));
        session.Revoke(Now.AddMinutes(9));

        Assert.Equal("sso", session.AuthMethod);
        Assert.Equal("10.0.0.1", session.IpAddress);
        Assert.Equal("agent", session.UserAgent);
        Assert.Equal(tenant, session.TenantId);
        Assert.Equal(Now.AddMinutes(5), session.LastActivityAt);
        Assert.Equal(Now.AddMinutes(6), session.RevokedAt);
        Assert.True(session.IsRevoked);
    }

    [Fact]
    public void Describe_ClearsBlankOriginAndRejectsABlankMethod()
    {
        var session = new UserSession(Guid.NewGuid(), SessionKinds.Session, Now);

        session.Describe("password", " ", null);

        Assert.Null(session.IpAddress);
        Assert.Null(session.UserAgent);
        _ = Assert.Throws<ArgumentException>(() => session.Describe(" ", null, null));
    }
}
