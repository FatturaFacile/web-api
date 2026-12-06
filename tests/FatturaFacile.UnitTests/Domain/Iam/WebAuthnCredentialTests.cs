// <copyright file="WebAuthnCredentialTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class WebAuthnCredentialTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_TrimsAndTruncatesTheName()
    {
        var trimmed = new WebAuthnCredential(Guid.NewGuid(), "cred", "key", "  Laptop ");
        var truncated = new WebAuthnCredential(Guid.NewGuid(), "cred", "key", new string('x', 200));

        Assert.Equal("Laptop", trimmed.Name);
        Assert.Equal(WebAuthnCredential.NameMaxLength, truncated.Name.Length);
    }

    [Fact]
    public void Constructor_ValidatesItsArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new WebAuthnCredential(Guid.Empty, "cred", "key", "n"));
        _ = Assert.Throws<ArgumentException>(() => new WebAuthnCredential(Guid.NewGuid(), " ", "key", "n"));
        _ = Assert.Throws<ArgumentException>(() => new WebAuthnCredential(Guid.NewGuid(), "cred", " ", "n"));
        _ = Assert.Throws<ArgumentException>(() => new WebAuthnCredential(Guid.NewGuid(), "cred", "key", " "));
    }

    [Fact]
    public void Describe_RecordsTheAuthenticatorMetadata()
    {
        var passkey = new WebAuthnCredential(Guid.NewGuid(), "cred", "key", "n");

        passkey.Describe(4, " guid ");
        var blank = new WebAuthnCredential(Guid.NewGuid(), "c2", "key", "n");
        blank.Describe(0, " ");

        Assert.Equal(4, passkey.SignCount);
        Assert.Equal("guid", passkey.Aaguid);
        Assert.Null(blank.Aaguid);
    }

    [Fact]
    public void RecordUse_RenameAndRevoke_ChangeTheState()
    {
        var passkey = new WebAuthnCredential(Guid.NewGuid(), "cred", "key", "n");

        passkey.RecordUse(Now, 12);
        passkey.Rename(" Phone ");
        passkey.Revoke(Now);
        passkey.Revoke(Now.AddDays(1));

        Assert.Equal(Now, passkey.LastUsedAt);
        Assert.Equal(12, passkey.SignCount);
        Assert.Equal("Phone", passkey.Name);
        Assert.True(passkey.IsRevoked);
        Assert.Equal(Now, passkey.RevokedAt);
    }
}
