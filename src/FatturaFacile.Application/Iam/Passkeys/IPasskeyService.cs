// <copyright file="IPasskeyService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// The WebAuthn relying party operations, kept behind an abstraction so that the Application layer does not depend
/// on a WebAuthn library. The ceremony state lives in <see cref="IPasskeyCeremonyStore"/>.
/// </summary>
public interface IPasskeyService
{
    /// <summary>
    /// Starts the registration ceremony of a new passkey.
    /// </summary>
    /// <param name="user">The signed-in user.</param>
    /// <param name="existingCredentialIds">The active credential identifiers of the user (excluded from the options).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ceremony identifier and the options for the browser credential creation.</returns>
    public Task<PasskeyChallenge> BeginRegistrationAsync(PasskeyUser user, IReadOnlyCollection<string> existingCredentialIds, CancellationToken cancellationToken);

    /// <summary>
    /// Verifies the attestation that completes a registration ceremony.
    /// </summary>
    /// <param name="userId">The signed-in user: the ceremony must have been started for the same user.</param>
    /// <param name="ceremonyId">The ceremony identifier returned by the begin call.</param>
    /// <param name="credential">The credential produced by the browser (JSON).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verified credential, or <see langword="null"/> when the ceremony is unknown, expired or invalid.</returns>
    public Task<PasskeyRegistration?> FinishRegistrationAsync(Guid userId, Guid ceremonyId, JsonElement credential, CancellationToken cancellationToken);

    /// <summary>
    /// Starts a discoverable-credential sign-in ceremony.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ceremony identifier and the options for the browser credential request.</returns>
    public Task<PasskeyChallenge> BeginLoginAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Verifies the assertion that completes a sign-in ceremony.
    /// </summary>
    /// <param name="ceremonyId">The ceremony identifier returned by the begin call.</param>
    /// <param name="credential">The assertion produced by the browser (JSON).</param>
    /// <param name="lookup">Finds a stored active credential by its identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verified assertion, or <see langword="null"/> when the ceremony or the assertion is not valid.</returns>
    public Task<PasskeyAssertion?> FinishLoginAsync(Guid ceremonyId, JsonElement credential, Func<string, CancellationToken, Task<PasskeyStoredCredential?>> lookup, CancellationToken cancellationToken);
}
