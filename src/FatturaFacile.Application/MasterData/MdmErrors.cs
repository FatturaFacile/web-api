// <copyright file="MdmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.MasterData;

/// <summary>The refusals of master data management.</summary>
public static class MdmErrors
{
    /// <summary>The candidate does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CandidateNotFound() => new("mdm_candidate_not_found", "Unknown duplicate candidate.", parameters: null);

    /// <summary>The candidate was already decided.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CandidateResolved() =>
        new("mdm_candidate_already_resolved", "This duplicate was already resolved.");

    /// <summary>A partner of the request does not exist or was already merged.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PartnerNotFound(string field) =>
        new("mdm_partner_not_found", field, "A partner does not exist or was already merged.");

    /// <summary>The survivor is not among the partners.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SurvivorInvalid() =>
        new("mdm_survivor_invalid", "survivor_partner_id", "The surviving partner is not one of the partners to merge.");

    /// <summary>A field resolution names an unknown field or partner.</summary>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FieldResolutionInvalid(string field) =>
        new("mdm_field_resolution_invalid", field, "The field resolution names an unknown field or partner.");

    /// <summary>The documents of a partner belong to a company the member may not work in.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException OutsideCompanyScope() =>
        new("mdm_merge_outside_company_scope", "A partner has documents in a company you cannot access.");
}
