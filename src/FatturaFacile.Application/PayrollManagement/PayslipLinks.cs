// <copyright file="PayslipLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Issues the links the employees open their payslips with; only the hash of the token is stored.</summary>
/// <param name="links">The links.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class PayslipLinks(IRepository<PayrollPayslipLink> links, ITenantProvider tenant, IDateTimeProvider clock)
{
    /// <summary>The days a link stays valid.</summary>
    public const int ValidDays = 30;

    private const int TokenBytes = 32;

    /// <summary>Gets the hash a token is stored with.</summary>
    /// <param name="token">The token.</param>
    /// <returns>The SHA-256 hash in lower case hexadecimal.</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    /// <summary>Issues a link for a payslip; the links issued before for it stop working.</summary>
    /// <param name="payslipId">The payslip.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The token (it cannot be read again).</returns>
    public async Task<string> IssueAsync(Guid payslipId, Guid employeeId, CancellationToken cancellationToken)
    {
        foreach (var old in await links.ListAsync(l => l.PayslipId == payslipId, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(old);
        }

        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenBytes));
        var link = new PayrollPayslipLink
        {
            PayslipId = payslipId,
            EmployeeId = employeeId,
            TokenHash = Hash(token),
            ExpiresAt = clock.UtcNow.AddDays(ValidDays),
        };
        link.AssignTenant(tenant.TenantId);
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        return token;
    }
}
