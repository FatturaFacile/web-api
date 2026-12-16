// <copyright file="LimitRequestRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>The rules every decision on a credit limit request follows (Laravel "LimitRequestService::assertDecidable").</summary>
public static class LimitRequestRules
{
    /// <summary>Fails unless the request waits for a decision.</summary>
    /// <param name="request">The request.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The request was already decided or cancelled.</exception>
    public static void EnsurePending(CreditLimitRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!string.Equals(request.Status, CreditLimitRequestStatuses.Pending, StringComparison.Ordinal))
        {
            throw CreditManagementErrors.LimitNotPending();
        }
    }

    /// <summary>Fails unless the request waits for a decision of a user other than its author.</summary>
    /// <param name="request">The request.</param>
    /// <param name="userId">The user who decides.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The request is not pending, or the user asked for it.</exception>
    public static void EnsureDecidable(CreditLimitRequest request, Guid? userId)
    {
        EnsurePending(request);
        if (request.RequestedBy is { } author && author == userId)
        {
            throw CreditManagementErrors.LimitSameUser();
        }
    }
}
