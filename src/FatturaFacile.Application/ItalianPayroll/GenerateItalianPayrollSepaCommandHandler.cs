// <copyright file="GenerateItalianPayrollSepaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="GenerateItalianPayrollSepaCommand"/>: one credit transfer in euro for each employee with a net salary above zero in the
/// distributions of the month. The payslips must be imported; an employee without a valid IBAN stops the file (422).
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="distributions">The payslip distributions.</param>
/// <param name="employees">The employees.</param>
/// <param name="protector">The protection of the IBANs.</param>
/// <param name="clock">The clock.</param>
public sealed class GenerateItalianPayrollSepaCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollDistribution> distributions,
    IRepository<Employee> employees,
    ISecretProtector protector,
    IDateTimeProvider clock)
    : IRequestHandler<GenerateItalianPayrollSepaCommand, LedgerExportFile>
{
    private const int NameLength = 70;

    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(GenerateItalianPayrollSepaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Short(string value) => value.Length > NameLength ? value[..NameLength] : value;

    private async Task<LedgerExportFile> HandleCoreAsync(GenerateItalianPayrollSepaCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.CedoliniImported, ItalianPayrollPeriodStatuses.Paid);
        var rows = (await distributions.ListAsync(d => d.PayrollPeriodId == period.Id && d.NetAmount > 0m, cancellationToken).ConfigureAwait(false))
            .OrderBy(d => d.Id).ToList();
        if (rows.Count == 0)
        {
            throw RequestValidationException.ForField("period", "The period has no net salary to pay.");
        }

        var ids = rows.ConvertAll(d => d.EmployeeId);
        var people = (await employees.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        var reference = string.Create(CultureInfo.InvariantCulture, $"{period.Month:00}/{period.Year:0000}");
        var payments = new List<Pain001Payment>();
        var missing = new List<string>();
        foreach (var row in rows)
        {
            var employee = people.GetValueOrDefault(row.EmployeeId);
            var iban = employee is null || string.IsNullOrEmpty(employee.Iban) ? string.Empty : IbanValidator.Normalize(protector.Unprotect(employee.Iban));
            if (employee is null || !IbanValidator.IsValid(iban))
            {
                missing.Add(employee is null ? row.EmployeeId.ToString("N", CultureInfo.InvariantCulture) : employee.EmployeeNumber);
                continue;
            }

            var name = Short(string.IsNullOrWhiteSpace(employee.FullName) ? employee.EmployeeNumber : employee.FullName);
            var endToEnd = string.Create(CultureInfo.InvariantCulture, $"SAL{period.Year:0000}{period.Month:00}{payments.Count + 1:0000}");
            payments.Add(new Pain001Payment(endToEnd, name, iban, ItalianPayrollAmounts.Round(row.NetAmount), "Stipendio " + reference));
        }

        if (missing.Count > 0)
        {
            throw RequestValidationException.ForField("period", $"These employees have no valid IBAN: {string.Join(", ", missing)}.");
        }

        var now = clock.UtcNow;
        var messageId = string.Create(CultureInfo.InvariantCulture, $"IPP{now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N")[..12]}");
        var document = new Pain001Document(
            messageId,
            now,
            Pain001Builder.Version03,
            Pain001Builder.SchemeIt,
            Short(request.DebtorName!),
            IbanValidator.Normalize(request.DebtorIban),
            "EUR",
            request.ExecutionDate!.Value,
            payments);
        var xml = Pain001Builder.Build(document);
        var fileName = string.Create(CultureInfo.InvariantCulture, $"sepa-{period.Year:0000}-{period.Month:00}.xml");
        return new LedgerExportFile(Encoding.UTF8.GetBytes(xml), "application/xml", fileName);
    }
}
