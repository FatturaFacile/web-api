// <copyright file="ImportCedoliniCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="ImportCedoliniCommand"/>: the pages of the bundle are matched to the employees of the company by tax code (or employee
/// number), each employee gets the pages in one PDF kept in the encrypted vault, and the distribution of the employee for the month points to it
/// (a distribution is created when the employee has none). A second import replaces the payslip of the employees it matches and keeps the old files.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="employees">The employees.</param>
/// <param name="distributions">The payslip distributions.</param>
/// <param name="documents">The documents.</param>
/// <param name="splitter">The PDF reader.</param>
/// <param name="vault">The encrypted vault.</param>
/// <param name="protector">The protection of the tax codes.</param>
/// <param name="tenant">The current company.</param>
public sealed class ImportCedoliniCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<Employee> employees,
    IRepository<ItalianPayrollDistribution> distributions,
    IRepository<ItalianPayrollDocument> documents,
    IPayslipPdfSplitter splitter,
    IDmsVault vault,
    ISecretProtector protector,
    ITenantProvider tenant)
    : IRequestHandler<ImportCedoliniCommand, CedoliniImportDto>
{
    private const int MaxPages = 2000;

    /// <inheritdoc/>
    public Task<CedoliniImportDto> Handle(ImportCedoliniCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CedoliniImportDto> HandleCoreAsync(ImportCedoliniCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.ExportedToCdl, ItalianPayrollPeriodStatuses.CedoliniImported);
        var content = request.BundlePdf!.Content;
        var texts = splitter.ReadPageTexts(content);
        if (texts is null || texts.Count == 0 || texts.Count > MaxPages)
        {
            throw RequestValidationException.ForField("bundle_pdf", "The bundle pdf field must be a readable PDF document.");
        }

        var legalEntity = period.LegalEntityId;
        var staff = await employees.ListAsync(e => legalEntity == null || e.LegalEntityId == legalEntity, cancellationToken).ConfigureAwait(false);
        var keys = staff.Select(e => new PayslipEmployeeKey(e.Id, Reveal(e.SwissAhvNumber), Reveal(e.ItalianCodiceFiscale), e.EmployeeNumber)).ToList();
        var plan = PayslipMatcher.Plan(texts, keys);
        var tenantId = tenant.TenantId ?? throw ItalianPayrollErrors.DocumentNotFound();
        var rows = (await distributions.ListAsync(d => d.PayrollPeriodId == period.Id, cancellationToken).ConfigureAwait(false)).ToList();
        var stored = new List<string>();
        try
        {
            foreach (var group in plan.Groups)
            {
                var pdf = splitter.ExtractPages(content, group.Pages);
                var receipt = await vault.StoreAsync(tenantId, pdf, cancellationToken).ConfigureAwait(false);
                stored.Add(receipt.StoragePath);
                var document = new ItalianPayrollDocument
                {
                    Kind = ItalianPayrollDocumentKinds.Cedolino,
                    Path = receipt.StoragePath,
                    Sha256 = Convert.ToHexStringLower(SHA256.HashData(pdf)),
                    SizeBytes = pdf.Length,
                };
                document.AssignTenant(tenantId);
                await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
                await AttachAsync(rows, period, group.EmployeeId, document.Id, tenantId, cancellationToken).ConfigureAwait(false);
            }
        }
        catch
        {
            foreach (var path in stored)
            {
                await vault.DeleteAsync(path).ConfigureAwait(false);
            }

            throw;
        }

        if (plan.Groups.Count > 0)
        {
            period.Status = ItalianPayrollPeriodStatuses.CedoliniImported;
            periods.Update(period);
        }

        return new CedoliniImportDto(texts.Count, texts.Count - plan.Unmatched.Count, plan.Groups.Count, plan.Unmatched);
    }

    private async Task AttachAsync(List<ItalianPayrollDistribution> rows, ItalianPayrollPeriod period, Guid employeeId, Guid documentId, Guid tenantId, CancellationToken cancellationToken)
    {
        var row = rows.Find(d => d.EmployeeId == employeeId);
        if (row is null)
        {
            row = new ItalianPayrollDistribution { PayrollPeriodId = period.Id, EmployeeId = employeeId, CedolinoPdfDocumentId = documentId };
            row.AssignTenant(tenantId);
            await distributions.AddAsync(row, cancellationToken).ConfigureAwait(false);
            rows.Add(row);
        }
        else
        {
            row.CedolinoPdfDocumentId = documentId;
            distributions.Update(row);
        }
    }

    private string? Reveal(string? value) => string.IsNullOrEmpty(value) ? null : protector.Unprotect(value);
}
