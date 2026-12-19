// <copyright file="DmsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The business errors of the document manager.</summary>
public static class DmsErrors
{
    /// <summary>Only owners and administrators may do this.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new("dms_forbidden", "Only owners and administrators can do this.");

    /// <summary>The caller is not the approver of the current step.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException NotApprover() =>
        new("dms_not_approver", "You are not the approver of the current step.");

    /// <summary>The caller is neither the requester nor a manager.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException CannotCancel() =>
        new("dms_cannot_cancel", "Only the requester or an administrator can cancel this request.");

    /// <summary>The document does not exist or is not visible to the role of the caller.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DocumentNotFound() => new("dms_document_not_found", "Document not found.", parameters: null);

    /// <summary>The approval request does not exist or its document is not visible to the role of the caller.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ApprovalRequestNotFound() => new("dms_approval_request_not_found", "Approval request not found.", parameters: null);

    /// <summary>The approval template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ApprovalTemplateNotFound() => new("dms_approval_template_not_found", "Approval template not found.", parameters: null);

    /// <summary>The approval request was already decided or cancelled.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NotPending() => new("dms_approval_not_pending", "This approval request is no longer pending.");

    /// <summary>The route of a template cannot change or go away while a request is pending on it.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException TemplateInUse() =>
        new("dms_approval_template_in_use", "The approval route cannot change while a request is pending on it.");

    /// <summary>The role of a step has no write access to the documents.</summary>
    /// <param name="index">The zero-based position of the step.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException RoleCannotDecide(int index) => new(
        "dms_role_cannot_decide",
        StepField(index, "approver_role"),
        "This role cannot decide a step: it has no write access to documents.");

    /// <summary>The user of a step is not an active member of the company.</summary>
    /// <param name="index">The zero-based position of the step.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ApproverNotMember(int index) => new(
        "dms_approver_not_member",
        StepField(index, "approver_user_id"),
        "The selected approver is not an active member of the company.");

    private static string StepField(int index, string field) =>
        string.Create(CultureInfo.InvariantCulture, $"steps.{index}.{field}");
}
