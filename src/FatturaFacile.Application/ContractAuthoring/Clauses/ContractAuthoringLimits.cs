// <copyright file="ContractAuthoringLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// The size limits of the authoring forms.
/// </summary>
public static class ContractAuthoringLimits
{
    /// <summary>Longest clause or fallback text.</summary>
    public const int BodyMaxLength = 100000;

    /// <summary>Highest fallback rank.</summary>
    public const int MaxFallbackRank = 50;

    /// <summary>Longest text of a contract version.</summary>
    public const int VersionBodyMaxLength = 500000;

    /// <summary>Longest review comment.</summary>
    public const int CommentMaxLength = 5000;

    /// <summary>Highest line a review comment can be anchored to.</summary>
    public const int MaxCommentLine = 1_000_000;

    /// <summary>Most signers of a signature request.</summary>
    public const int MaxSigners = 20;

    /// <summary>Longest name or e-mail address of a signer.</summary>
    public const int SignerFieldMaxLength = 255;
}
