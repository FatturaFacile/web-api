// <copyright file="SoftAuthenticator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Iam;

/// <summary>
/// A WebAuthn authenticator in software: one ES256 credential that answers registration (attestation "none") and login
/// ceremonies of the relying party "localhost".
/// </summary>
internal sealed class SoftAuthenticator : IDisposable
{
    private const byte UserPresentAndVerified = 0x05;

    private const byte AttestedData = 0x40;

    private readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

    /// <summary>Gets the identifier of the credential.</summary>
    public byte[] CredentialId { get; } = RandomNumberGenerator.GetBytes(32);

    /// <summary>Gets the identifier of the credential as the browser sends it.</summary>
    public string Id => Base64Url.EncodeToString(CredentialId);

    public void Dispose() => _key.Dispose();

    /// <summary>Answers a registration ceremony.</summary>
    /// <param name="challenge">The base 64 URL challenge of the options.</param>
    /// <param name="aaguid">The model of the authenticator.</param>
    /// <returns>The credential.</returns>
    public JsonElement Attest(string challenge, Guid aaguid)
    {
        var point = _key.ExportParameters(includePrivateParameters: false).Q;
        byte[] cose = [0xA5, 0x01, 0x02, 0x03, 0x26, 0x20, 0x01, 0x21, .. Bytes(point.X!), 0x22, .. Bytes(point.Y!)];
        var length = new byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(length, (ushort)CredentialId.Length);
        byte[] data = [.. Header(UserPresentAndVerified | AttestedData, 0), .. aaguid.ToByteArray(bigEndian: true), .. length, .. CredentialId, .. cose];
        byte[] attestation = [0xA3, .. Text("fmt"), .. Text("none"), .. Text("attStmt"), 0xA0, .. Text("authData"), .. Bytes(data)];
        return Credential(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["attestationObject"] = Base64Url.EncodeToString(attestation),
            ["clientDataJSON"] = Base64Url.EncodeToString(ClientData("webauthn.create", challenge)),
            ["transports"] = Array.Empty<string>(),
        });
    }

    /// <summary>Answers a login ceremony.</summary>
    /// <param name="challenge">The base 64 URL challenge of the options.</param>
    /// <param name="signCount">The signature counter.</param>
    /// <param name="userHandle">The user handle, or null.</param>
    /// <returns>The assertion.</returns>
    public JsonElement Assert(string challenge, uint signCount, byte[]? userHandle)
    {
        var data = Header(UserPresentAndVerified, signCount);
        var clientData = ClientData("webauthn.get", challenge);
        byte[] signed = [.. data, .. SHA256.HashData(clientData)];
        var signature = _key.SignData(signed, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
        var response = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["authenticatorData"] = Base64Url.EncodeToString(data),
            ["clientDataJSON"] = Base64Url.EncodeToString(clientData),
            ["signature"] = Base64Url.EncodeToString(signature),
        };
        if (userHandle is not null)
        {
            response["userHandle"] = Base64Url.EncodeToString(userHandle);
        }

        return Credential(response);
    }

    private static byte[] ClientData(string type, string challenge) =>
        Encoding.UTF8.GetBytes($$"""{"type":"{{type}}","challenge":"{{challenge}}","origin":"https://localhost","crossOrigin":false}""");

    private static byte[] Header(int flags, uint signCount)
    {
        var counter = new byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(counter, signCount);
        return [.. SHA256.HashData("localhost"u8), (byte)flags, .. counter];
    }

    /// <summary>CBOR text string shorter than 24 bytes.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The encoded text.</returns>
    private static byte[] Text(string value) => [(byte)(0x60 + value.Length), .. Encoding.ASCII.GetBytes(value)];

    /// <summary>CBOR byte string of 24 to 255 bytes, or longer with a two-byte length.</summary>
    /// <param name="value">The bytes.</param>
    /// <returns>The encoded bytes.</returns>
    private static byte[] Bytes(byte[] value) =>
        value.Length <= byte.MaxValue
            ? [0x58, (byte)value.Length, .. value]
            : [0x59, (byte)(value.Length >> 8), (byte)value.Length, .. value];

    private JsonElement Credential(Dictionary<string, object?> response) => JsonSerializer.SerializeToElement(new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["id"] = Id,
        ["rawId"] = Id,
        ["type"] = "public-key",
        ["response"] = response,
        ["clientExtensionResults"] = new Dictionary<string, object?>(StringComparer.Ordinal),
    });
}
