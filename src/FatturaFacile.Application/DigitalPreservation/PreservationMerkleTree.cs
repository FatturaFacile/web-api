// <copyright file="PreservationMerkleTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Builds the Merkle root of the SHA-256 hashes of the files of a batch.</summary>
public static class PreservationMerkleTree
{
    /// <summary>Computes the root: the hashes are the leaves, each level hashes the pairs and an odd node is paired with itself.</summary>
    /// <param name="leaves">The hexadecimal SHA-256 hashes of the files, in the order of the batch.</param>
    /// <returns>The root as lowercase hexadecimal text.</returns>
    /// <exception cref="ArgumentException">There are no leaves.</exception>
    public static string Root(IReadOnlyList<string> leaves)
    {
        ArgumentNullException.ThrowIfNull(leaves);
        if (leaves.Count == 0)
        {
            throw new ArgumentException("A Merkle tree needs at least one leaf.", nameof(leaves));
        }

        var level = leaves.Select(Convert.FromHexString).ToList();
        while (level.Count > 1)
        {
            var next = new List<byte[]>((level.Count + 1) / 2);
            for (var index = 0; index < level.Count; index += 2)
            {
                var left = level[index];
                var right = index + 1 < level.Count ? level[index + 1] : left;
                next.Add(SHA256.HashData([.. left, .. right]));
            }

            level = next;
        }

        return Convert.ToHexStringLower(level[0]);
    }

    /// <summary>Tells whether the hashes of the files still give a root.</summary>
    /// <param name="leaves">The hexadecimal SHA-256 hashes of the files, in the order of the batch.</param>
    /// <param name="root">The root to compare with.</param>
    /// <returns>True when there are hashes, they are well formed and give the root.</returns>
    public static bool Matches(IReadOnlyList<string> leaves, string? root)
    {
        ArgumentNullException.ThrowIfNull(leaves);
        if (leaves.Count == 0 || string.IsNullOrEmpty(root))
        {
            return false;
        }

        try
        {
            return string.Equals(Root(leaves), root, StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>Computes the hash of the archive package: the submission package chained to the previous batch.</summary>
    /// <param name="pdvSha256">The hash of the submission package.</param>
    /// <param name="merkleRoot">The Merkle root.</param>
    /// <param name="previousBatchSha256">The archive hash of the previous batch, if any.</param>
    /// <returns>The hash.</returns>
    public static string ArchiveHash(string pdvSha256, string merkleRoot, string? previousBatchSha256)
    {
        ArgumentNullException.ThrowIfNull(pdvSha256);
        ArgumentNullException.ThrowIfNull(merkleRoot);
        var text = $"pda|{pdvSha256}|{merkleRoot}|{previousBatchSha256}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
}
