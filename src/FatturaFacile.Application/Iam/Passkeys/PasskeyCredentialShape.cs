// <copyright file="PasskeyCredentialShape.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Structural check of the credential JSON sent by the browser (id string and response object).
/// </summary>
public static class PasskeyCredentialShape
{
    /// <summary>
    /// Determines whether the value has a string "id" and an object "response".
    /// </summary>
    /// <param name="credential">The credential JSON.</param>
    /// <returns><see langword="true"/> when the shape is acceptable.</returns>
    public static bool IsValid(JsonElement credential) =>
        credential.ValueKind == JsonValueKind.Object
        && HasStringId(credential)
        && HasObjectResponse(credential);

    private static bool HasStringId(JsonElement credential) =>
        credential.TryGetProperty("id", out var id)
        && id.ValueKind == JsonValueKind.String
        && !string.IsNullOrWhiteSpace(id.GetString());

    private static bool HasObjectResponse(JsonElement credential) =>
        credential.TryGetProperty("response", out var response)
        && response.ValueKind == JsonValueKind.Object;
}
