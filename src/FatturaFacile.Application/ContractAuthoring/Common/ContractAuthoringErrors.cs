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

    /// <summary>The code of a negotiation round that was closed already.</summary>
    public const string RoundClosedCode = "contract_authoring_round_closed";

    /// <summary>The code of a document version that does not exist.</summary>
    public const string VersionNotFoundCode = "contract_authoring_version_not_found";

    /// <summary>The code of a template that does not exist.</summary>
    public const string TemplateNotFoundCode = "contract_authoring_template_not_found";

    /// <summary>The code of a signature request that does not exist.</summary>
    public const string SignatureRequestNotFoundCode = "contract_authoring_signature_request_not_found";

    /// <summary>The code of a template that is not active.</summary>
    public const string TemplateInactiveCode = "contract_authoring_template_inactive";

    /// <summary>The code of a template made for the other kind of contract.</summary>
    public const string TemplateWrongKindCode = "contract_authoring_template_wrong_kind";

    /// <summary>The code of a template with a clause that is not approved.</summary>
    public const string TemplateClauseNotApprovedCode = "contract_authoring_template_clause_not_approved";

    /// <summary>The code of required template variables without a value.</summary>
    public const string TemplateMissingVariablesCode = "contract_authoring_template_missing_variables";

    /// <summary>The code of placeholders the template does not declare.</summary>
    public const string TemplateUndeclaredPlaceholdersCode = "contract_authoring_template_undeclared_placeholders";

    /// <summary>The code of a fallback rank the clause does not have.</summary>
    public const string NoFallbackRankCode = "contract_authoring_no_fallback_rank";

    /// <summary>The code of a signature request for a text of another contract.</summary>
    public const string SignatureVersionMismatchCode = "contract_authoring_signature_version_mismatch";

    /// <summary>The code of a text that has a running signature request.</summary>
    public const string SignaturePendingExistsCode = "contract_authoring_signature_pending_exists";

    /// <summary>The code of a signature provider that is not available.</summary>
    public const string SignatureProviderUnknownCode = "contract_authoring_signature_provider_unknown";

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

    /// <summary>Gets the error of a negotiation round that was closed already.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RoundClosed() =>
        new(RoundClosedCode, "The negotiation round is already closed.");

    /// <summary>Gets the error of a document version that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException VersionNotFound() => new(VersionNotFoundCode, "The document version does not exist.", parameters: null);

    /// <summary>Gets the error of a contract template that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException TemplateNotFound() => new(TemplateNotFoundCode, "The template does not exist.", parameters: null);

    /// <summary>Gets the error of a signature request that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SignatureRequestNotFound() => new(SignatureRequestNotFoundCode, "The signature request does not exist.", parameters: null);

    /// <summary>Gets the error of a template that is not active.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException TemplateInactive() =>
        new(TemplateInactiveCode, "Only an active template can be assembled.");

    /// <summary>Gets the error of a template made for the other kind of contract.</summary>
    /// <param name="kind">The kind the template is made for.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException TemplateWrongKind(string? kind) =>
        new(TemplateWrongKindCode, $"The template is made for {kind} contracts.", Parameters("kind", kind));

    /// <summary>Gets the error of a template that holds a clause that is not approved.</summary>
    /// <param name="clause">The code of the clause, or a dash when the clause is gone.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException TemplateClauseNotApproved(string clause) =>
        new(TemplateClauseNotApprovedCode, $"The clause {clause} is not approved.", Parameters("clause", clause));

    /// <summary>Gets the error of required template variables that have no value.</summary>
    /// <param name="names">The names of the variables, separated by commas.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException TemplateMissingVariables(string names) =>
        new(TemplateMissingVariablesCode, $"These variables need a value: {names}.", Parameters("names", names));

    /// <summary>Gets the error of placeholders in the text that the template does not declare.</summary>
    /// <param name="names">The names of the placeholders, separated by commas.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException TemplateUndeclaredPlaceholders(string names) =>
        new(TemplateUndeclaredPlaceholdersCode, $"The text has placeholders that are not declared: {names}.", Parameters("names", names));

    /// <summary>Gets the error of a fallback rank the clause does not have.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoFallbackRank() =>
        new(NoFallbackRankCode, "The clause has no fallback with this rank.");

    /// <summary>Gets the error of a signature request for a text of another contract.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException SignatureVersionMismatch() =>
        new(SignatureVersionMismatchCode, "The document version does not belong to this contract.");

    /// <summary>Gets the error of a text that has a signature request that is running.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException SignaturePendingExists() =>
        new(SignaturePendingExistsCode, "This document version has a signature request that is not closed.");

    /// <summary>Gets the error of a signature provider that is not available.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException SignatureProviderUnknown() =>
        new(SignatureProviderUnknownCode, "The signature provider is not available.");

    private static Dictionary<string, object?> Parameters(string name, string? value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
