// <copyright file="ImportAccountingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="ImportAccountingCommand"/>: the figures must balance (gross wages = net payable + employee INPS + IRPEF + surtaxes),
/// every role with an amount needs its ledger account, and the entry is posted on the last day of the month.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
/// <param name="settings">The ledger accounts of the roles.</param>
/// <param name="distributions">The payslip distributions.</param>
/// <param name="employees">The employees.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="fiscalPeriods">The fiscal period resolver.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="actor">The acting user.</param>
/// <param name="tenant">The current company.</param>
public sealed class ImportAccountingCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    IRepository<ItalianPayrollGlAccountSetting> settings,
    IRepository<ItalianPayrollDistribution> distributions,
    IRepository<Employee> employees,
    JournalPostingService posting,
    FiscalPeriodResolver fiscalPeriods,
    AccountingCurrency currency,
    ClosingActor actor,
    ITenantProvider tenant)
    : IRequestHandler<ImportAccountingCommand, AccountingImportDto>
{
    private const string EntryPrefix = "IPP-";
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int SuffixLength = 10;
    private const decimal Tolerance = 0.01m;

    /// <inheritdoc/>
    public Task<AccountingImportDto> Handle(ImportAccountingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<(string Role, decimal Debit, decimal Credit)> Buckets(ItalianPayrollAccountingImport figures) =>
    [
        (ItalianPayrollGlRoles.GrossWages, figures.TotalGrossWages, 0m),
        (ItalianPayrollGlRoles.EmployerInps, figures.InpsEmployerContribution + figures.InailAccrual, 0m),
        (ItalianPayrollGlRoles.TfrAccrual, figures.TfrMonthlyAccrual, 0m),
        (ItalianPayrollGlRoles.NetPayable, 0m, figures.NetPayable),
        (ItalianPayrollGlRoles.InpsPayable, 0m, figures.InpsEmployeeWithholding + figures.InpsEmployerContribution + figures.InailAccrual),
        (ItalianPayrollGlRoles.IrpefPayable, 0m, figures.IrpefWithholding),
        (ItalianPayrollGlRoles.AddizionaliPayable, 0m, figures.RegionalMunicipalAddizionali),
        (ItalianPayrollGlRoles.TfrFund, 0m, figures.TfrMonthlyAccrual),
    ];

    private async Task<AccountingImportDto> HandleCoreAsync(ImportAccountingCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        if (await imports.AnyAsync(i => i.PayrollPeriodId == period.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ItalianPayrollErrors.AccountingAlreadyImported();
        }

        var figures = new ItalianPayrollAccountingImport
        {
            PayrollPeriodId = period.Id,
            TotalGrossWages = request.TotalGrossWages!.Value,
            InpsEmployeeWithholding = request.InpsEmployeeWithholding!.Value,
            InpsEmployerContribution = request.InpsEmployerContribution!.Value,
            IrpefWithholding = request.IrpefWithholding!.Value,
            RegionalMunicipalAddizionali = request.RegionalMunicipalAddizionali!.Value,
            TfrMonthlyAccrual = request.TfrMonthlyAccrual!.Value,
            TfrFondoTesoreriaOrPrevidenza = request.TfrFondoTesoreriaOrPrevidenza!.Value,
            InailAccrual = request.InailAccrual ?? 0m,
            NetPayable = request.NetPayable!.Value,
        };
        var withheld = figures.InpsEmployeeWithholding + figures.IrpefWithholding + figures.RegionalMunicipalAddizionali;
        if (Math.Abs(figures.TotalGrossWages - withheld - figures.NetPayable) > Tolerance)
        {
            throw ItalianPayrollErrors.Unbalanced();
        }

        await CheckEmployeesAsync(request, cancellationToken).ConfigureAwait(false);
        figures.GlJournalEntryId = await PostAsync(period, figures, cancellationToken).ConfigureAwait(false);
        figures.AssignTenant(tenant.TenantId);
        await imports.AddAsync(figures, cancellationToken).ConfigureAwait(false);
        await RecordNetsAsync(period, request.EmployeeNets, cancellationToken).ConfigureAwait(false);
        return new AccountingImportDto(figures.Id, figures.GlJournalEntryId, ItalianPayrollAmounts.Text(figures.NetPayable));
    }

    private async Task CheckEmployeesAsync(ImportAccountingCommand request, CancellationToken cancellationToken)
    {
        var nets = request.EmployeeNets ?? [];
        for (var index = 0; index < nets.Count; index++)
        {
            var id = nets[index].EmployeeId!.Value;
            if (!await employees.AnyAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false))
            {
                var key = ItalianPayrollRules.ItemKey("employee_nets", index, "employee_id");
                throw RequestValidationException.ForField(key, $"The selected {ItalianPayrollRules.Label(key)} is invalid.");
            }
        }
    }

    private async Task<Guid?> PostAsync(ItalianPayrollPeriod period, ItalianPayrollAccountingImport figures, CancellationToken cancellationToken)
    {
        var accounts = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Role, s => s.AccountId, StringComparer.Ordinal);
        var accountingCurrency = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> lines = [];
        foreach (var (role, debit, credit) in Buckets(figures))
        {
            var net = ItalianPayrollAmounts.Round(debit - credit);
            if (net == 0m)
            {
                continue;
            }

            if (!accounts.TryGetValue(role, out var accountId))
            {
                throw ItalianPayrollErrors.AccountNotConfigured(role);
            }

            lines.Add(new JournalPostingLine
            {
                AccountId = accountId,
                DebitAmount = net > 0m ? net : 0m,
                CreditAmount = net < 0m ? -net : 0m,
                Currency = accountingCurrency,
                Description = "Italian payroll: " + role,
            });
        }

        if (lines.Count == 0)
        {
            return null;
        }

        var date = new DateOnly(period.Year, period.Month, DateTime.DaysInMonth(period.Year, period.Month));
        var fiscalPeriod = await fiscalPeriods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
        var label = string.Create(CultureInfo.InvariantCulture, $"Italian payroll {period.Year:0000}-{period.Month:00}");
        var entry = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = fiscalPeriod.Id,
                PostingDate = date,
                DocumentDate = date,
                EntryNumber = EntryPrefix + RandomNumberGenerator.GetString(Alphabet, SuffixLength),
                JournalType = JournalTypes.Standard,
                Description = label,
                SourceDocumentType = JournalTypes.ItalianPayrollPeriodSource,
                SourceDocumentId = period.Id,
                DocumentNumber = label,
                Status = JournalStatuses.Posted,
                Lines = lines,
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        return entry.Entry.Id;
    }

    private async Task RecordNetsAsync(ItalianPayrollPeriod period, IReadOnlyList<EmployeeNetInput>? nets, CancellationToken cancellationToken)
    {
        if (nets is null or { Count: 0 })
        {
            return;
        }

        var rows = (await distributions.ListAsync(d => d.PayrollPeriodId == period.Id, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var net in nets)
        {
            var row = rows.Find(d => d.EmployeeId == net.EmployeeId);
            if (row is null)
            {
                row = new ItalianPayrollDistribution { PayrollPeriodId = period.Id, EmployeeId = net.EmployeeId!.Value, NetAmount = net.NetAmount!.Value };
                row.AssignTenant(tenant.TenantId);
                await distributions.AddAsync(row, cancellationToken).ConfigureAwait(false);
                rows.Add(row);
            }
            else
            {
                row.NetAmount = net.NetAmount!.Value;
                distributions.Update(row);
            }
        }
    }
}
