// <copyright file="Fido2PasskeyServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Text.Json;
using FatturaFacile.Application.Iam.Passkeys;
using FatturaFacile.Infrastructure.Iam.Passkeys;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Iam;

/// <summary>
/// The passkey ceremonies over the real relying party, answered by a software authenticator.
/// </summary>
public sealed class Fido2PasskeyServiceTests
{
    private static readonly PasskeyUser User = new(Guid.NewGuid(), "ada@passkey.test", "Ada");

    [Fact]
    public async Task ARegisteredPasskey_SignsIn()
    {
        await using var services = Services();
        var passkeys = services.GetRequiredService<IPasskeyService>();
        using var authenticator = new SoftAuthenticator();
        var aaguid = Guid.NewGuid();

        var begun = await passkeys.BeginRegistrationAsync(User, [], default);
        var registration = await passkeys.FinishRegistrationAsync(User.Id, begun.CeremonyId, authenticator.Attest(Challenge(begun), aaguid), default);

        Assert.NotNull(registration);
        Assert.Equal(authenticator.Id, registration.CredentialId);
        Assert.Equal(aaguid.ToString("D"), registration.Aaguid);
        var stored = new PasskeyStoredCredential(registration.CredentialId, User.Id, registration.PublicKey, registration.SignCount);
        var login = await passkeys.BeginLoginAsync(default);

        var assertion = await passkeys.FinishLoginAsync(login.CeremonyId, authenticator.Assert(Challenge(login), 7, User.Id.ToByteArray()), Lookup(stored), default);
        var replayed = await passkeys.FinishLoginAsync(login.CeremonyId, authenticator.Assert(Challenge(login), 8, User.Id.ToByteArray()), Lookup(stored), default);

        Assert.Equal(new PasskeyAssertion(registration.CredentialId, 7), assertion);
        Assert.Null(replayed);
    }

    [Fact]
    public async Task AnUnknownModel_HasNoAaguid_AndExistingCredentialsAreExcluded()
    {
        await using var services = Services();
        var passkeys = services.GetRequiredService<IPasskeyService>();
        using var authenticator = new SoftAuthenticator();
        var existing = Base64Url.EncodeToString([1, 2, 3, 4]);

        var begun = await passkeys.BeginRegistrationAsync(User, [existing], default);
        var registration = await passkeys.FinishRegistrationAsync(User.Id, begun.CeremonyId, authenticator.Attest(Challenge(begun), Guid.Empty), default);

        Assert.Equal(existing, begun.Options.GetProperty("excludeCredentials")[0].GetProperty("id").GetString());
        Assert.NotNull(registration);
        Assert.Null(registration.Aaguid);
    }

    [Fact]
    public async Task Registration_RefusesUnknownForeignAndForgedCeremonies()
    {
        await using var services = Services();
        var passkeys = services.GetRequiredService<IPasskeyService>();
        using var authenticator = new SoftAuthenticator();
        var foreign = await passkeys.BeginRegistrationAsync(User, [], default);
        var forged = await passkeys.BeginRegistrationAsync(User, [], default);
        var garbled = await passkeys.BeginRegistrationAsync(User, [], default);
        var empty = await passkeys.BeginRegistrationAsync(User, [], default);

        Assert.Null(await passkeys.FinishRegistrationAsync(User.Id, Guid.NewGuid(), Json("{}"), default));
        Assert.Null(await passkeys.FinishRegistrationAsync(Guid.NewGuid(), foreign.CeremonyId, authenticator.Attest(Challenge(foreign), Guid.Empty), default));
        Assert.Null(await passkeys.FinishRegistrationAsync(User.Id, forged.CeremonyId, authenticator.Attest(Challenge(foreign), Guid.Empty), default));
        Assert.Null(await passkeys.FinishRegistrationAsync(User.Id, garbled.CeremonyId, Json("{}"), default));
        Assert.Null(await passkeys.FinishRegistrationAsync(User.Id, empty.CeremonyId, Json("null"), default));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"user\":\"0190a000-0000-7000-8000-00000000000a\"}")]
    [InlineData("not json")]
    public async Task Registration_RefusesADamagedCeremony(string stored)
    {
        await using var services = Services();
        var ceremony = Guid.NewGuid();
        await services.GetRequiredService<IPasskeyCeremonyStore>().SaveAsync(ceremony, stored, TimeSpan.FromMinutes(5), default);

        var registration = await services.GetRequiredService<IPasskeyService>().FinishRegistrationAsync(User.Id, ceremony, Json("{}"), default);

        Assert.Null(registration);
    }

    [Fact]
    public async Task Login_RefusesUnknownCeremoniesCredentialsAndOwners()
    {
        await using var services = Services();
        var passkeys = services.GetRequiredService<IPasskeyService>();
        using var authenticator = new SoftAuthenticator();
        var begun = await passkeys.BeginRegistrationAsync(User, [], default);
        var registration = await passkeys.FinishRegistrationAsync(User.Id, begun.CeremonyId, authenticator.Attest(Challenge(begun), Guid.Empty), default);
        Assert.NotNull(registration);
        var stored = new PasskeyStoredCredential(registration.CredentialId, User.Id, registration.PublicKey, -5);

        var unknown = await passkeys.BeginLoginAsync(default);
        var noId = await passkeys.BeginLoginAsync(default);
        var nullId = await passkeys.BeginLoginAsync(default);
        var stranger = await passkeys.BeginLoginAsync(default);
        var noHandle = await passkeys.BeginLoginAsync(default);
        var badKey = await passkeys.BeginLoginAsync(default);

        Assert.Null(await passkeys.FinishLoginAsync(Guid.NewGuid(), Json("{}"), Lookup(stored), default));
        Assert.Null(await passkeys.FinishLoginAsync(unknown.CeremonyId, authenticator.Assert(Challenge(unknown), 1, userHandle: null), Lookup(null), default));
        Assert.Null(await passkeys.FinishLoginAsync(noId.CeremonyId, Json("{}"), Lookup(stored), default));
        Assert.Null(await passkeys.FinishLoginAsync(nullId.CeremonyId, Json("{\"id\":null}"), Lookup(stored), default));
        Assert.Null(await passkeys.FinishLoginAsync(stranger.CeremonyId, authenticator.Assert(Challenge(stranger), 1, Guid.NewGuid().ToByteArray()), Lookup(stored), default));

        // A login without named credentials needs the user handle.
        Assert.Null(await passkeys.FinishLoginAsync(noHandle.CeremonyId, authenticator.Assert(Challenge(noHandle), 1, userHandle: null), Lookup(stored), default));
        Assert.Null(await passkeys.FinishLoginAsync(badKey.CeremonyId, authenticator.Assert(Challenge(badKey), 1, User.Id.ToByteArray()), Lookup(stored with { PublicKey = "***" }), default));
    }

    [Fact]
    public async Task Arguments_AreRequired()
    {
        await using var services = Services();
        var passkeys = services.GetRequiredService<IPasskeyService>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => passkeys.BeginRegistrationAsync(null!, [], default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => passkeys.BeginRegistrationAsync(User, null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => passkeys.FinishLoginAsync(Guid.NewGuid(), default, null!, default));
    }

    private static ServiceProvider Services()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { ["Passkeys:CeremonyLifetimeSeconds"] = "1" })
            .Build();
        var services = new ServiceCollection();
        _ = services.AddPasskeys(configuration);
        return services.BuildServiceProvider();
    }

    private static string Challenge(PasskeyChallenge begun) => begun.Options.GetProperty("challenge").GetString()!;

    private static JsonElement Json(string value)
    {
        using var document = JsonDocument.Parse(value);
        return document.RootElement.Clone();
    }

    private static Func<string, CancellationToken, Task<PasskeyStoredCredential?>> Lookup(PasskeyStoredCredential? stored) =>
        (_, _) => Task.FromResult(stored);
}
