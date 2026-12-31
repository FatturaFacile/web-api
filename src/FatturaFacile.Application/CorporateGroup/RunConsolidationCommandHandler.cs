// <copyright file="RunConsolidationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// Handles <see cref="RunConsolidationCommand"/>: the user needs the permission on every company asked for. Companies at equity
/// and inactive companies are left out; a proportional company counts at the share owned.
/// </summary>
/// <param name="access">The access rules.</param>
/// <param name="companies">The companies.</param>
/// <param name="books">The books.</param>
/// <param name="runs">The runs.</param>
/// <param name="lines">The accounts of the runs.</param>
/// <param name="eliminations">The eliminations of the runs.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a run.")]
public sealed class RunConsolidationCommandHandler(
    CorporateAccess access,
    IRepository<Company> companies,
    ConsolidationBooksReader books,
    IRepository<CorporateConsolidationRun> runs,
    IRepository<CorporateConsolidationLine> lines,
    IRepository<CorporateConsolidationElimination> eliminations,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RunConsolidationCommand, ConsolidationReportDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationReportDto> Handle(RunConsolidationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationReportDto> HandleCoreAsync(RunConsolidationCommand request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.ConsolidationRun, companyId: null);
        var all = await companies.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var ids = request.CompanyIds is { Count: > 0 } sent ? sent.Distinct().ToList() : [.. all.Select(c => c.Id)];
        if (ids.Exists(id => all.All(c => c.Id != id)))
        {
            throw RequestValidationException.ForField("company_ids", "The selected company ids is invalid.");
        }

        ids.ForEach(id => actor.Require(CompanyPermissions.ConsolidationRun, id));
        var included = all
            .Where(c => ids.Contains(c.Id) && c.IsActive && !string.Equals(c.ConsolidationMethod, CompanyConsolidationMethods.Equity, StringComparison.Ordinal))
            .OrderBy(c => c.Code, StringComparer.Ordinal)
            .ToList();
        if (included.Count == 0)
        {
            throw CorporateGroupErrors.NoCompanyToConsolidate();
        }

        var (from, to) = (request.PeriodStart!.Value, request.PeriodEnd!.Value);
        var currency = (request.GroupCurrency ?? included[0].Currency).ToUpperInvariant();
        var rates = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (code, rate) in request.ExchangeRates ?? new Dictionary<string, decimal>(StringComparer.Ordinal))
        {
            rates[code.ToUpperInvariant()] = rate;
        }

        var missing = included.Find(c => !string.Equals(c.Currency, currency, StringComparison.Ordinal) && !rates.ContainsKey(c.Currency));
        if (missing is not null)
        {
            throw CorporateGroupErrors.RateMissing(missing.Currency, currency);
        }

        var run = new CorporateConsolidationRun
        {
            Name = string.IsNullOrWhiteSpace(request.Name)
                ? string.Create(CultureInfo.InvariantCulture, $"Consolidation {from:yyyy-MM-dd} / {to:yyyy-MM-dd}")
                : request.Name.Trim(),
            PeriodStart = from,
            PeriodEnd = to,
            GroupCurrency = currency,
            CompanyIds = [.. included.Select(c => c.Id)],
            ExchangeRates = rates,
        };
        var shares = included.ToDictionary(
            c => c.Id,
            c => string.Equals(c.ConsolidationMethod, CompanyConsolidationMethods.Proportional, StringComparison.Ordinal) ? c.OwnershipPercentage / 100m : 1m);
        var (postings, offsets) = await books.ReadAsync(run, included.ToDictionary(c => c.Id), shares, cancellationToken).ConfigureAwait(false);
        var (accounts, removed) = ConsolidationCalculator.Calculate(run, shares, postings, offsets);
        run.EliminatedTransactions = removed.Select(e => e.IntercompanyTransactionId).Distinct().Count();

        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        foreach (var account in accounts)
        {
            await lines.AddAsync(account, cancellationToken).ConfigureAwait(false);
        }

        foreach (var elimination in removed)
        {
            await eliminations.AddAsync(elimination, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ConsolidationReportBuilder.Build(mapper, run, accounts, removed);
    }
}
