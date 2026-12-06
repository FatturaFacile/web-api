// <copyright file="SaveLedgerAccountMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Handles <see cref="SaveLedgerAccountMappingCommand"/> (Laravel "SaveAccountMappingHandler"): refuses a mapping to itself, a
/// duplicate target and active allocations above 100 percent per source account and target standard.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="companies">The company scope provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveLedgerAccountMappingCommandHandler(
    IRepository<LedgerAccountMapping> mappings,
    IRepository<LedgerAccount> accounts,
    ICompanyBranchProvider companies,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveLedgerAccountMappingCommand, LedgerAccountMappingDto>
{
    /// <summary>
    /// The standard of an account that comes from no template.
    /// </summary>
    public const string CustomStandard = "custom";

    /// <inheritdoc/>
    public Task<LedgerAccountMappingDto> Handle(SaveLedgerAccountMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Filled(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private async Task<LedgerAccountMappingDto> HandleCoreAsync(SaveLedgerAccountMappingCommand command, CancellationToken cancellationToken)
    {
        var existing = command.Id is { } id
            ? await mappings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw LedgerErrors.MappingMissing()
            : null;
        var source = await accounts.GetByIdAsync(command.SourceAccountId ?? Guid.Empty, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.AccountMissing();
        if (command.TargetAccountId == source.Id)
        {
            throw LedgerErrors.SelfMapping();
        }

        var target = command.TargetAccountId is { } targetId
            ? await accounts.GetByIdAsync(targetId, cancellationToken).ConfigureAwait(false) ?? throw LedgerErrors.AccountMissing()
            : null;

        var values = new LedgerAccountMappingValues(
            source.Id,
            target?.Id,
            Filled(command.SourceStandard) ?? source.TemplateCode ?? CustomStandard,
            Filled(command.TargetStandard) ?? target?.TemplateCode ?? CustomStandard,
            Filled(command.TargetAccountCode) ?? target?.AccountCode ?? string.Empty,
            Filled(command.TargetAccountName) ?? target?.Name ?? command.TargetAccountCode ?? string.Empty,
            Filled(command.MappingType) ?? MappingTypes.Direct,
            command.IsBidirectional ?? true,
            command.AllocationPercentage ?? LedgerAccountMapping.FullAllocation,
            command.Notes,
            command.IsActive ?? true);
        await EnsureUniqueAndWithinAllocationAsync(values, command.Id, cancellationToken).ConfigureAwait(false);

        var companyId = companies.ActiveCompanyId ?? source.CompanyId;
        LedgerAccountMapping mapping;
        if (existing is not null)
        {
            existing.Apply(values);
            existing.AssignCompany(companyId);
            mapping = existing;
        }
        else
        {
            mapping = new LedgerAccountMapping(values);
            if (companyId is not null)
            {
                mapping.AssignCompany(companyId);
            }

            await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LedgerAccountPresenter.ToDto(mapping, source);
    }

    private async Task EnsureUniqueAndWithinAllocationAsync(LedgerAccountMappingValues values, Guid? ignore, CancellationToken cancellationToken)
    {
        var sourceId = values.SourceAccountId;
        var standard = values.TargetStandard;
        var code = values.TargetAccountCode;
        if (await mappings.AnyAsync(m => m.SourceAccountId == sourceId && m.TargetStandard == standard && m.TargetAccountCode == code && m.Id != ignore, cancellationToken).ConfigureAwait(false))
        {
            throw LedgerErrors.DuplicateMapping();
        }

        if (!values.IsActive)
        {
            return;
        }

        var others = await mappings.ListAsync(m => m.SourceAccountId == sourceId && m.TargetStandard == standard && m.IsActive && m.Id != ignore, cancellationToken).ConfigureAwait(false);
        if (others.Sum(m => m.AllocationPercentage) + values.AllocationPercentage > LedgerAccountMapping.FullAllocation + LedgerAccountMapping.AllocationTolerance)
        {
            throw LedgerErrors.AllocationExceeded(standard);
        }
    }
}
