// <copyright file="PreservationMerkleTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Builds the Merkle root of the SHA-256 hashes of the files of a batch.</summary>
public static class PreservationMerkleTree
{
    /// <summary>The sibling sits on the left of the node it proves.</summary>
    public const string Left = "left";

    /// <summary>The sibling sits on the right of the node it proves.</summary>
    public const string Right = "right";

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

    /// <summary>Builds the proof that a leaf belongs to the tree: the sibling of the leaf on each level, up to the root.</summary>
    /// <param name="leaves">The hexadecimal SHA-256 hashes of the files, in the order of the batch.</param>
    /// <param name="index">The place of the leaf to prove.</param>
    /// <returns>The steps from the leaf up to the root; none for a tree of one leaf.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The index is not the place of a leaf.</exception>
    public static IReadOnlyList<PreservationMerkleStep> Proof(IReadOnlyList<string> leaves, int index)
    {
        ArgumentNullException.ThrowIfNull(leaves);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, leaves.Count);
        var level = leaves.Select(Convert.FromHexString).ToList();
        var steps = new List<PreservationMerkleStep>();
        var position = index;
        while (level.Count > 1)
        {
            var siblingIsRight = position % 2 == 0;
            var siblingIndex = siblingIsRight ? position + 1 : position - 1;
            var sibling = siblingIndex < level.Count ? level[siblingIndex] : level[position];
            steps.Add(new PreservationMerkleStep(Convert.ToHexStringLower(sibling), siblingIsRight ? Right : Left));
            var next = new List<byte[]>((level.Count + 1) / 2);
            for (var at = 0; at < level.Count; at += 2)
            {
                var left = level[at];
                var right = at + 1 < level.Count ? level[at + 1] : left;
                next.Add(SHA256.HashData([.. left, .. right]));
            }

            level = next;
            position /= 2;
        }

        return steps;
    }

    /// <summary>Tells whether a leaf and its proof give a root.</summary>
    /// <param name="leaf">The hexadecimal SHA-256 hash of the file.</param>
    /// <param name="proof">The steps from the leaf up to the root.</param>
    /// <param name="root">The root to compare with.</param>
    /// <returns>True when the leaf folds into the root; false when it does not or a hash is malformed.</returns>
    public static bool VerifyProof(string leaf, IReadOnlyList<PreservationMerkleStep> proof, string? root)
    {
        ArgumentNullException.ThrowIfNull(leaf);
        ArgumentNullException.ThrowIfNull(proof);
        if (string.IsNullOrEmpty(root))
        {
            return false;
        }

        try
        {
            var current = Convert.FromHexString(leaf);
            foreach (var step in proof)
            {
                var sibling = Convert.FromHexString(step.Hash);
                current = string.Equals(step.Position, Left, StringComparison.Ordinal)
                    ? SHA256.HashData([.. sibling, .. current])
                    : SHA256.HashData([.. current, .. sibling]);
            }

            return string.Equals(Convert.ToHexStringLower(current), root, StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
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
