// <copyright file="FakePasskeyService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Iam.Passkeys;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A deterministic <see cref="IPasskeyService"/> for the HTTP tests: the cryptography of the ceremony is replaced by
/// the bookkeeping of the ceremony identifiers. A credential whose id is "bad" never verifies.
/// </summary>
public sealed class FakePasskeyService : IPasskeyService
{
    private readonly ConcurrentDictionary<Guid, Guid?> _ceremonies = new();

    public Task<PasskeyChallenge> BeginRegistrationAsync(PasskeyUser user, IReadOnlyCollection<string> existingCredentialIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(existingCredentialIds);
        var id = Guid.NewGuid();
        _ceremonies[id] = user.Id;
        return Task.FromResult(new PasskeyChallenge(id, Options(user.Name, existingCredentialIds.Count)));
    }

    public Task<PasskeyRegistration?> FinishRegistrationAsync(Guid userId, Guid ceremonyId, JsonElement credential, CancellationToken cancellationToken)
    {
        var credentialId = credential.GetProperty("id").GetString()!;
        var known = _ceremonies.TryRemove(ceremonyId, out var owner) && owner == userId && !string.Equals(credentialId, "bad", StringComparison.Ordinal);
        return Task.FromResult<PasskeyRegistration?>(known ? new PasskeyRegistration(credentialId, "AAAA", 1, null) : null);
    }

    public Task<PasskeyChallenge> BeginLoginAsync(CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        _ceremonies[id] = null;
        return Task.FromResult(new PasskeyChallenge(id, Options("login", 0)));
    }

    public Task<PasskeyAssertion?> FinishLoginAsync(Guid ceremonyId, JsonElement credential, Func<string, CancellationToken, Task<PasskeyStoredCredential?>> lookup, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lookup);
        return FinishLoginCoreAsync(ceremonyId, credential, lookup, cancellationToken);
    }

    private static JsonElement Options(string label, int excluded)
    {
        var json = string.Create(CultureInfo.InvariantCulture, $"{{\"challenge\":\"AAAA\",\"label\":\"{label}\",\"excluded\":{excluded}}}");
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private async Task<PasskeyAssertion?> FinishLoginCoreAsync(Guid ceremonyId, JsonElement credential, Func<string, CancellationToken, Task<PasskeyStoredCredential?>> lookup, CancellationToken cancellationToken)
    {
        if (!_ceremonies.TryRemove(ceremonyId, out var owner) || owner is not null)
        {
            return null;
        }

        var found = await lookup(credential.GetProperty("id").GetString()!, cancellationToken);
        return found is null ? null : new PasskeyAssertion(found.CredentialId, found.SignCount + 1);
    }
}
