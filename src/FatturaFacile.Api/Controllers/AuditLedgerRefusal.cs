// <copyright file="AuditLedgerRefusal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The refusal of a write on the audit ledger.
/// </summary>
public static class AuditLedgerRefusal
{
    /// <summary>
    /// The problem code of the refusal; the translation key is "problems.audit_ledger_immutable".
    /// </summary>
    public const string Code = "audit_ledger_immutable";

    /// <summary>
    /// Writes the 405 problem response with the "Allow: GET" header.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="problems">The writer of problem responses.</param>
    /// <returns>A task that completes when the response is written.</returns>
    public static Task WriteAsync(HttpContext context, ProblemResponseWriter problems)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(problems);
        context.Response.Headers.Allow = "GET";
        return problems.WriteAsync(context, new ProblemDescriptor(StatusCodes.Status405MethodNotAllowed, Code, "Audit ledger entries are immutable and can never be edited or deleted."));
    }
}
