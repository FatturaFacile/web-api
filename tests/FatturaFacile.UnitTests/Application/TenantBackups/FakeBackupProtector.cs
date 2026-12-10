// <copyright file="FakeBackupProtector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.TenantBackups;

namespace FatturaFacile.UnitTests.Application.TenantBackups;

/// <summary>
/// A protector that "encrypts" by prefixing the bytes with "ENC:" and "signs" by prefixing the manifest with "sig:".
/// </summary>
public sealed class FakeBackupProtector : IBackupArchiveProtector
{
    private static readonly byte[] Prefix = Encoding.ASCII.GetBytes("ENC:");

    public bool IsEncrypted(ReadOnlySpan<byte> content) => content.StartsWith(Prefix);

    public byte[] Encrypt(ReadOnlySpan<byte> plain) => [.. Prefix, .. plain.ToArray()];

    public byte[]? Decrypt(ReadOnlySpan<byte> encrypted) => IsEncrypted(encrypted) && encrypted.Length > Prefix.Length + 0 && encrypted[Prefix.Length] != (byte)'!' ? encrypted[Prefix.Length..].ToArray() : null;

    public string Sign(string manifest) => "sig:" + manifest;

    public bool Verify(string manifest, string signature) => string.Equals(signature, "sig:" + manifest, StringComparison.Ordinal);
}
