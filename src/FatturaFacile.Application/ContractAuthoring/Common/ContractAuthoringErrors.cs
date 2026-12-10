// <copyright file="ContractAuthoringErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// The errors of the contract authoring tools: the clause library, the redlining and the negotiation rounds.
/// </summary>
public static class ContractAuthoringErrors
{
    /// <summary>The code of a clause that does not exist.</summary>
    public const string ClauseNotFoundCode = "contract_authoring_clause_not_found";

    /// <summary>The code of a fallback that does not exist in the clause.</summary>
    public const string FallbackNotFoundCode = "contract_authoring_fallback_not_found";

    /// <summary>The code of a review comment that does not exist.</summary>
    public const string CommentNotFoundCode = "contract_authoring_comment_not_found";

    /// <summary>The code of a negotiation round that does not exist.</summary>
    public const string RoundNotFoundCode = "contract_authoring_round_not_found";

    /// <summary>The code of a retired clause that gets a new version.</summary>
    public const string RetiredNoVersionsCode = "contract_authoring_retired_no_versions";

    /// <summary>The code of a clause without a version that is approved.</summary>
    public const string NoVersionToApproveCode = "contract_authoring_no_version_to_approve";

    /// <summary>The code of a retired clause that is reused.</summary>
    public const string RetiredNoReuseCode = "contract_authoring_retired_no_reuse";

    /// <summary>The code of a fallback rank that is taken.</summary>
    public const string RankUsedCode = "contract_authoring_rank_used";

    /// <summary>The code of a review comment that was resolved already.</summary>
    public const string CommentResolvedCode = "contract_authoring_comment_resolved";

    /// <summary>The code of a negotiation round opened while another one is open.</summary>
    public const string RoundOpenCode = "contract_authoring_round_open";

    /// <summary>Gets the error of a clause that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ClauseNotFound() => new(ClauseNotFoundCode, "The clause does not exist.", parameters: null);

    /// <summary>Gets the error of a fallback that the clause does not have.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException FallbackNotFound() => new(FallbackNotFoundCode, "The fallback does not exist.", parameters: null);

    /// <summary>Gets the error of a review comment that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CommentNotFound() => new(CommentNotFoundCode, "The comment does not exist.", parameters: null);

    /// <summary>Gets the error of a negotiation round that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException RoundNotFound() => new(RoundNotFoundCode, "The negotiation round does not exist.", parameters: null);

    /// <summary>Gets the error of a retired clause that cannot get a version.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RetiredNoVersions() =>
        new(RetiredNoVersionsCode, "A retired clause cannot get new versions.");

    /// <summary>Gets the error of a clause without a version that cannot be approved.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoVersionToApprove() =>
        new(NoVersionToApproveCode, "A clause without a version cannot be approved.");

    /// <summary>Gets the error of a retired clause that cannot be reused.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RetiredNoReuse() =>
        new(RetiredNoReuseCode, "A retired clause cannot be reused.");

    /// <summary>Gets the error of a fallback rank that another fallback holds.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RankUsed() =>
        new(RankUsedCode, "This fallback rank is already used.");

    /// <summary>Gets the error of a review comment that was resolved already.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException CommentResolved() =>
        new(CommentResolvedCode, "The comment is already resolved.");

    /// <summary>Gets the error of a contract that has an open negotiation round.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RoundOpen() =>
        new(RoundOpenCode, "Close the open negotiation round first.");
}
