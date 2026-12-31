// <copyright file="ExportHealthExpensesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="ExportHealthExpensesQuery"/>.</summary>
/// <param name="expenses">The expenses.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="protector">Reads the protected fiscal codes.</param>
public sealed class ExportHealthExpensesQueryHandler(
    IRepository<HealthExpense> expenses,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ISecretProtector protector)
    : IRequestHandler<ExportHealthExpensesQuery, HealthExpenseExportDto>
{
    /// <inheritdoc/>
    public Task<HealthExpenseExportDto> Handle(ExportHealthExpensesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Money(decimal? amount) => amount?.ToString("0.00", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string IssuerVatNumber(string? vatNumber)
    {
        var number = vatNumber ?? string.Empty;
        return number.StartsWith("IT", StringComparison.OrdinalIgnoreCase) ? number[2..] : number;
    }

    private async Task<HealthExpenseExportDto> HandleCoreAsync(ExportHealthExpensesQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var rows = await expenses.ListAsync(e => e.PaymentDate >= first && e.PaymentDate <= last, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var vatNumber = IssuerVatNumber(tenant?.VatNumber);
        return new HealthExpenseExportDto(
            HealthExpenseFormat.Status,
            year,
            [.. rows.OrderBy(e => e.PaymentDate).ThenBy(e => e.DocumentNumber, StringComparer.Ordinal).Select(e => Row(e, vatNumber))]);
    }

    private HealthExpenseExportRow Row(HealthExpense expense, string vatNumber) => new()
    {
        IssuerVatNumber = vatNumber,
        IssueDate = Day(expense.IssueDate),
        Device = expense.DeviceNumber,
        DocumentNumber = expense.DocumentNumber,
        PaymentDate = Day(expense.PaymentDate),
        AdvancePaymentFlag = expense.IsAdvancePayment ? "1" : string.Empty,
        Operation = expense.Operation,
        CitizenFiscalCode = expense.PatientOpposition || expense.PatientFiscalCodeProtected is null
            ? string.Empty
            : protector.Unprotect(expense.PatientFiscalCodeProtected),
        ExpenseType = expense.ExpenseType,
        ExpenseFlag = expense.ExpenseFlag ?? string.Empty,
        Amount = Money(expense.Amount),
        TaxRate = Money(expense.TaxRate),
        VatNature = expense.VatNature ?? string.Empty,
        TraceablePayment = expense.PaymentTraceable ? "SI" : "NO",
        DocumentKind = expense.DocumentKind,
        OppositionFlag = expense.PatientOpposition ? "1" : "0",
    };
}
