// <copyright file="GetExpenseLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="GetExpenseLookupsQuery"/>.</summary>
/// <param name="categories">The categories.</param>
/// <param name="actors">The actors.</param>
/// <param name="tenantContext">The company defaults.</param>
/// <param name="strategies">The fiscal strategies.</param>
/// <param name="users">The user directory.</param>
public sealed class GetExpenseLookupsQueryHandler(
    IRepository<ExpenseCategory> categories,
    ExpenseActors actors,
    ExpenseTenantContext tenantContext,
    ExpenseStrategyRegistry strategies,
    IUserDirectory users)
    : IRequestHandler<GetExpenseLookupsQuery, ExpenseLookupsDto>
{
    /// <inheritdoc/>
    public async Task<ExpenseLookupsDto> Handle(GetExpenseLookupsQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var jurisdiction = await tenantContext.JurisdictionAsync(cancellationToken).ConfigureAwait(false);
        return new ExpenseLookupsDto(
            await CategoriesAsync(cancellationToken).ConfigureAwait(false),
            ExpenseReportStatuses.All,
            ExpensePaymentMethods.All,
            ExpenseCalculationSources.All,
            ExpenseDestinationTypes.All,
            ExpenseAllowanceMethods.All,
            ExpenseReconciliationStatuses.All,
            jurisdiction,
            strategies.For(jurisdiction).NoticeCodes,
            await tenantContext.BaseCurrencyAsync(cancellationToken).ConfigureAwait(false),
            await EmployeesAsync(cancellationToken).ConfigureAwait(false));
    }

    private async Task<IReadOnlyList<ExpenseCategoryDto>> CategoriesAsync(CancellationToken cancellationToken)
    {
        var rows = await categories.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        return
        [
            .. rows
                .OrderBy(c => c.TenantId is null ? 1 : 0)
                .ThenBy(c => c.SortOrder)
                .ThenBy(c => c.Id)
                .Where(c => seen.Add(c.Code))
                .Select(c => new ExpenseCategoryDto(
                    c.Id,
                    c.Code,
                    c.Name,
                    "expenseManagement.category." + c.Code,
                    c.IsMeal,
                    c.IsLodging,
                    c.IsTransport,
                    c.IsMileage,
                    c.VatRecoverable,
                    c.RequiresReceipt)),
        ];
    }

    private async Task<IReadOnlyList<ExpenseEmployeeDto>> EmployeesAsync(CancellationToken cancellationToken)
    {
        var ids = await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false)
            ? await actors.ListMemberIdsAsync(cancellationToken).ConfigureAwait(false)
            : [actors.RequireUserId()];
        List<ExpenseEmployeeDto> employees = [];
        foreach (var id in ids)
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } info)
            {
                employees.Add(new ExpenseEmployeeDto(id, info.Name));
            }
        }

        return [.. employees.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ThenBy(e => e.Id)];
    }
}
