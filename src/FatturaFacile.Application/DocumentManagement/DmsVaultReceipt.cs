// <copyright file="DmsVaultReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Where and how the vault stored a file.</summary>
/// <param name="StoragePath">The path relative to the vault.</param>
/// <param name="EncryptedSizeBytes">The size of the encrypted file.</param>
/// <param name="Algorithm">The algorithm that encrypted the file.</param>
/// <param name="KeyVersion">The version of the key that encrypted the file.</param>
public sealed record DmsVaultReceipt(string StoragePath, long EncryptedSizeBytes, string Algorithm, int KeyVersion);
