// <copyright file="TenantContextHeaders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Tenancy;

/// <summary>
/// Request headers and query parameters of the tenant context.
/// </summary>
public static class TenantContextHeaders
{
    /// <summary>
    /// The header naming the active tenant.
    /// </summary>
    public const string TenantId = "X-Tenant-Id";

    /// <summary>
    /// The header declaring the authenticated user.
    /// </summary>
    public const string UserId = "X-User-Id";

    /// <summary>
    /// The header naming the active company.
    /// </summary>
    public const string CompanyId = "X-Company-Id";

    /// <summary>
    /// The header naming the active branch.
    /// </summary>
    public const string BranchId = "X-Branch-Id";

    /// <summary>
    /// The header the branch selector of the frontend sends; it wins over <see cref="BranchId"/>.
    /// </summary>
    public const string ActiveBranchId = "X-Active-Branch-Id";

    /// <summary>
    /// The query parameter naming the active tenant.
    /// </summary>
    public const string TenantIdQuery = "tenant_id";

    /// <summary>
    /// The query parameter declaring the authenticated user.
    /// </summary>
    public const string UserIdQuery = "user_id";

    /// <summary>
    /// The query parameter naming the active company.
    /// </summary>
    public const string CompanyIdQuery = "company_id";

    /// <summary>
    /// The query parameter naming the active branch.
    /// </summary>
    public const string BranchIdQuery = "branch_id";

    /// <summary>
    /// Reads a context value: the header first, then the query parameter.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="header">The header name.</param>
    /// <param name="query">The query parameter name.</param>
    /// <returns>The value, or <see langword="null"/> when absent.</returns>
    public static string? Read(HttpRequest request, string header, string query)
    {
        ArgumentNullException.ThrowIfNull(request);
        string? fromHeader = request.Headers[header];
        if (!string.IsNullOrWhiteSpace(fromHeader))
        {
            return fromHeader;
        }

        string? fromQuery = request.Query[query];
        return string.IsNullOrWhiteSpace(fromQuery) ? null : fromQuery;
    }

    /// <summary>
    /// Reads the requested branch: the "X-Active-Branch-Id" header, then "X-Branch-Id", then the "branch_id" query
    /// parameter, which lists also use as a filter and therefore comes last.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The raw branch identifier, or <see langword="null"/>.</returns>
    public static string? ReadBranch(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string? active = request.Headers[ActiveBranchId];
        return string.IsNullOrWhiteSpace(active) ? Read(request, BranchId, BranchIdQuery) : active;
    }

    /// <summary>
    /// Reads the requested company: the "X-Company-Id" header, then the "company_id" query parameter, which lists also
    /// use as a filter: a query value that is no identifier is left to the endpoint to report.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The raw company identifier, or <see langword="null"/>.</returns>
    public static string? ReadCompany(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string? fromHeader = request.Headers[CompanyId];
        if (!string.IsNullOrWhiteSpace(fromHeader))
        {
            return fromHeader;
        }

        return Guid.TryParse(request.Query[CompanyIdQuery], out var company) ? company.ToString("D") : null;
    }
}
