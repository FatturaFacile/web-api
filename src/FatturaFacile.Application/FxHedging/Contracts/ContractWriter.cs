// <copyright file="ContractWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Creates and changes the contracts (Laravel "FxContractService::create" and "update").</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="companies">The companies.</param>
/// <param name="profile">The tenant profile.</param>
/// <param name="clock">The clock.</param>
public sealed class ContractWriter(IRepository<FxDerivativeContract> contracts, IRepository<Company> companies, FxTenantProfile profile, IDateTimeProvider clock)
{
    /// <summary>Adds a draft contract to the unit of work.</summary>
    /// <param name="body">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract; the caller saves the unit of work.</returns>
    /// <exception cref="BusinessRuleViolationException">The jurisdiction has no rule set, or a rule of the instrument is broken.</exception>
    /// <exception cref="EntityNotFoundException">The company does not exist.</exception>
    /// <exception cref="ConflictException">The contract code is already used.</exception>
    public async Task<FxDerivativeContract> CreateAsync(ContractFields body, CancellationToken cancellationToken)
    {
        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        if (!FxHedgingDefaults.Jurisdictions.Contains(facts.Jurisdiction, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.UnsupportedJurisdiction(facts.Jurisdiction);
        }

        var terms = ContractTerms.From(body).Normalise();
        await EnsureCompanyAsync(terms.CompanyId, cancellationToken).ConfigureAwait(false);
        var code = terms.ContractCode ?? await NextCodeAsync(cancellationToken).ConfigureAwait(false);
        if (await contracts.AnyAsync(c => c.ContractCode == code, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.ContractCodeTaken(code);
        }

        var contract = new FxDerivativeContract
        {
            ContractCode = code,
            Status = FxContractStatuses.Draft,
            Jurisdiction = facts.Jurisdiction,
            ReportingCurrency = facts.ReportingCurrency,
        };
        terms.ApplyTo(contract);
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        return contract;
    }

    /// <summary>Changes a draft contract; the caller saves the unit of work.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed contract.</returns>
    /// <exception cref="EntityNotFoundException">The contract or the company does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The contract is not a draft, or a rule of the instrument is broken.</exception>
    /// <exception cref="ConflictException">The contract code is already used.</exception>
    public async Task<FxDerivativeContract> UpdateAsync(Guid id, ContractFields body, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        if (!string.Equals(contract.Status, FxContractStatuses.Draft, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.ContractNotEditable(contract.Status);
        }

        var terms = ContractTerms.Merge(contract, body).Normalise();
        await EnsureCompanyAsync(terms.CompanyId, cancellationToken).ConfigureAwait(false);
        if (terms.ContractCode is { } code
            && !string.Equals(code, contract.ContractCode, StringComparison.Ordinal)
            && await contracts.AnyAsync(c => c.ContractCode == code, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.ContractCodeTaken(code);
        }

        terms.ApplyTo(contract);
        contract.ContractCode = terms.ContractCode ?? contract.ContractCode;
        contracts.Update(contract);
        return contract;
    }

    private async Task EnsureCompanyAsync(Guid? companyId, CancellationToken cancellationToken)
    {
        if (companyId is { } id && !await companies.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.CompanyNotFound();
        }
    }

    private async Task<string> NextCodeAsync(CancellationToken cancellationToken)
    {
        var year = clock.UtcNow.Year;
        var next = await contracts.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) + 1;
        while (true)
        {
            var code = string.Create(CultureInfo.InvariantCulture, $"FXH-{year}-{next:0000}");
            if (!await contracts.AnyAsync(c => c.ContractCode == code, cancellationToken).ConfigureAwait(false))
            {
                return code;
            }

            next++;
        }
    }
}
