// <copyright file="ShortTimeClaims.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Finds and presents the short-time work cases and claims.</summary>
/// <param name="cases">The cases.</param>
/// <param name="claims">The claims.</param>
/// <param name="lines">The lines of the claims.</param>
/// <param name="employees">The employees.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ShortTimeClaims(
    IRepository<PayrollShortTimeCase> cases,
    IRepository<PayrollShortTimeClaim> claims,
    IRepository<PayrollShortTimeClaimLine> lines,
    PayrollEmployees employees,
    IMapper mapper)
{
    /// <summary>The wage type of the compensation on the payroll inputs of a month.</summary>
    public const string WageTypeCode = "2030";

    /// <summary>Finds a case of the company.</summary>
    /// <param name="id">The identifier of the case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case of the company.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The case does not exist.</exception>
    public async Task<PayrollShortTimeCase> RequireCaseAsync(Guid id, CancellationToken cancellationToken) =>
        await cases.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.ShortTimeCaseNotFound();

    /// <summary>Finds a claim of the company.</summary>
    /// <param name="id">The identifier of the claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The claim of the company.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The claim does not exist.</exception>
    public async Task<PayrollShortTimeClaim> RequireClaimAsync(Guid id, CancellationToken cancellationToken) =>
        await claims.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.ShortTimeClaimNotFound();

    /// <summary>Lists the employees of a claim, by name.</summary>
    /// <param name="claimId">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the names of the employees.</returns>
    public async Task<IReadOnlyList<PayrollShortTimeClaimLineDto>> LinesOfAsync(Guid claimId, CancellationToken cancellationToken)
    {
        var own = await lines.ListAsync(l => l.ClaimId == claimId, cancellationToken).ConfigureAwait(false);
        var known = await employees.ByIdAsync([.. own.Select(l => l.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. own
                .Select(l => mapper.Map<PayrollShortTimeClaimLineDto>(l) with { EmployeeName = known.TryGetValue(l.EmployeeId, out var employee) ? employee.FullName : string.Empty })
                .OrderBy(l => l.EmployeeName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(l => l.EmployeeId),
        ];
    }

    /// <summary>Presents a claim with its employees.</summary>
    /// <param name="claim">The claim to present.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The claim with its lines.</returns>
    public Task<PayrollShortTimeClaimDto> PresentAsync(PayrollShortTimeClaim claim, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return PresentCoreAsync(claim, cancellationToken);
    }

    /// <summary>Presents cases with their claims, without the lines of the claims.</summary>
    /// <param name="rows">The cases.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cases by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, PayrollShortTimeCaseDto>> PresentCasesAsync(IReadOnlyCollection<PayrollShortTimeCase> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCasesCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, PayrollShortTimeCaseDto>> PresentCasesCoreAsync(IReadOnlyCollection<PayrollShortTimeCase> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(c => c.Id).ToList();
        var own = (await claims.ListAsync(c => ids.Contains(c.CaseId), cancellationToken).ConfigureAwait(false))
            .OrderByDescending(c => c.Year).ThenByDescending(c => c.Month)
            .ToLookup(c => c.CaseId);
        return rows.ToDictionary(c => c.Id, c => mapper.Map<PayrollShortTimeCaseDto>(c) with { Claims = [.. own[c.Id].Select(mapper.Map<PayrollShortTimeClaimDto>)] });
    }

    private async Task<PayrollShortTimeClaimDto> PresentCoreAsync(PayrollShortTimeClaim claim, CancellationToken cancellationToken) =>
        mapper.Map<PayrollShortTimeClaimDto>(claim) with { Lines = await LinesOfAsync(claim.Id, cancellationToken).ConfigureAwait(false) };
}
