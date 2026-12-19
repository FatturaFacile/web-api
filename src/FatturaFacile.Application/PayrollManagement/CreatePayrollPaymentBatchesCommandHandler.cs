// <copyright file="CreatePayrollPaymentBatchesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CreatePayrollPaymentBatchesCommand"/>: the payout of every payslip goes to the IBAN of the employee.</summary>
/// <param name="runs">The shared steps of the run routes.</param>
/// <param name="employees">The employees.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="batches">The payment batches.</param>
/// <param name="paymentLines">The payments of the batches.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class CreatePayrollPaymentBatchesCommandHandler(
    PayrollRuns runs,
    PayrollEmployees employees,
    IRepository<PayrollEmployeeProfile> profiles,
    IRepository<BankAccount> bankAccounts,
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> paymentLines,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<CreatePayrollPaymentBatchesCommand, IReadOnlyList<PayrollPaymentBatchDto>>
{
    private const string Format = "pain.001";
    private const string PainVersion = "09";
    private const int IbanMaxLength = 34;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollPaymentBatchDto>> Handle(CreatePayrollPaymentBatchesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string RandomText(int length) => Guid.NewGuid().ToString("N")[..length].ToUpperInvariant();

    private static string? Normalize(string? iban)
    {
        var text = new string([.. (iban ?? string.Empty).Where(c => !char.IsWhiteSpace(c))]).ToUpperInvariant();
        return text.Length == 0 ? null : text[..Math.Min(text.Length, IbanMaxLength)];
    }

    private async Task<IReadOnlyList<PayrollPaymentBatchDto>> HandleCoreAsync(CreatePayrollPaymentBatchesCommand request, CancellationToken cancellationToken)
    {
        var run = await runs.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, PayrollRunStatuses.Final, StringComparison.Ordinal))
        {
            throw PayrollErrors.RunNotFinal();
        }

        var allocations = request.Allocations!;
        var slips = (await runs.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false)).Where(p => p.PayoutAmount > 0m).ToList();
        var ids = slips.Select(p => p.EmployeeId).Distinct().ToList();
        var people = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var stored = (await profiles.ListAsync(p => ids.Contains(p.EmployeeId), cancellationToken).ConfigureAwait(false)).GroupBy(p => p.EmployeeId).ToDictionary(g => g.Key, g => g.First());
        var open = slips.ToList();
        var created = new List<PayrollPaymentBatchDto>();
        for (var index = 0; index < allocations.Count; index++)
        {
            var allocation = allocations[index];
            var account = await bankAccounts.GetByIdAsync(allocation.BankAccountId!.Value, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.AllocationBankAccountInvalid(index);
            await RequireEmployeesAsync(allocation, index, cancellationToken).ConfigureAwait(false);
            List<PayrollPayslip> chosen = allocation.EmployeeIds is { Count: > 0 } wanted
                ? [.. open.Where(p => wanted.Contains(p.EmployeeId))]
                : [.. open.Where(p => allocation.DepartmentId is null || people.GetValueOrDefault(p.EmployeeId)?.DepartmentId == allocation.DepartmentId)];
            var payable = chosen.Where(p => Normalize(stored.GetValueOrDefault(p.EmployeeId)?.Iban ?? people.GetValueOrDefault(p.EmployeeId)?.Iban) is not null).ToList();
            if (payable.Count == 0)
            {
                continue;
            }

            _ = open.RemoveAll(payable.Contains);
            created.Add(await CreateBatchAsync(run, account, payable, people, stored, cancellationToken).ConfigureAwait(false));
        }

        if (created.Count == 0)
        {
            throw PayrollErrors.NothingToPay();
        }

        await runs.RecordAsync(run, PayrollRunEventActions.PaymentBatchesCreated, reason: null, PayrollRunTotals.Of(slips), cancellationToken).ConfigureAwait(false);
        return created;
    }

    private async Task RequireEmployeesAsync(PayrollPaymentAllocation allocation, int index, CancellationToken cancellationToken)
    {
        if (allocation.EmployeeIds is not { Count: > 0 } requested)
        {
            return;
        }

        var known = await employees.ByIdAsync([.. requested.OfType<Guid>()], cancellationToken).ConfigureAwait(false);
        if (requested.Any(id => id is not { } value || !known.ContainsKey(value)))
        {
            throw PayrollErrors.AllocationEmployeeInvalid(index);
        }
    }

    private async Task<PayrollPaymentBatchDto> CreateBatchAsync(
        PayrollRunRecord run,
        BankAccount account,
        IReadOnlyList<PayrollPayslip> payable,
        IReadOnlyDictionary<Guid, Employee> people,
        IReadOnlyDictionary<Guid, PayrollEmployeeProfile> stored,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var reference = string.Create(CultureInfo.InvariantCulture, $"PAYROLL-{run.Year:0000}{run.Month:00}-{RandomText(6)}");
        var batch = new PaymentBatch(account.Id, reference, PaymentBatchMethods.SwissQrPain001, Format, PainVersion, run.PaymentDate ?? today, run.Currency, currentUser.UserId);
        var remittance = string.Create(CultureInfo.InvariantCulture, $"Salary {run.Year:0000}-{run.Month:00}");
        var number = 0;
        foreach (var payslip in payable)
        {
            number++;
            var person = people.GetValueOrDefault(payslip.EmployeeId);
            var iban = Normalize(stored.GetValueOrDefault(payslip.EmployeeId)?.Iban ?? person?.Iban)!;
            var name = payslip.EmployeeName.Length > 0 ? payslip.EmployeeName : person?.FullName ?? string.Empty;
            var line = new PaymentLine(batch.Id, number, name.Length > 0 ? name : iban, iban, payslip.PayoutAmount, run.Currency, "INSTR-" + RandomText(10), "E2E-" + RandomText(12), batch.ExecutionDate);
            line.SetReferences("employee", payslip.EmployeeId, recipientBic: null, remittance, structuredCreditorRef: null, invoiceId: null);
            await paymentLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        batch.SetTotals(payable.Sum(p => p.PayoutAmount), payable.Count);
        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        return new PayrollPaymentBatchDto
        {
            Id = batch.Id,
            BankAccountId = account.Id,
            BatchReference = batch.BatchReference,
            TotalAmount = FrontierDecimals.Money(batch.TotalAmount),
            ItemCount = batch.ItemCount,
            Status = batch.Status,
        };
    }
}
