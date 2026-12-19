// <copyright file="DmsRetentionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The business errors of the retention policies.</summary>
public static class DmsRetentionErrors
{
    /// <summary>The policy does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException NotFound() =>
        new("dms_retention_policy_not_found", "Retention policy not found.", parameters: null);
}
