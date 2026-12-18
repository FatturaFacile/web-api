// <copyright file="SplitPayslipsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Handles <see cref="SplitPayslipsCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="batches">The batches.</param>
/// <param name="payslips">The payslip access.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="splitter">The PDF splitter.</param>
/// <param name="store">The file store.</param>
/// <param name="dossiers">The dossier access.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SplitPayslipsCommandHandler(
    IRepository<Employee> employees,
    IRepository<PayslipSplitBatch> batches,
    PayslipAccess payslips,
    PayslipPublisher publisher,
    IPayslipPdfSplitter splitter,
    IHrDocumentFileStore store,
    DossierAccess dossiers,
    HrAudit audit,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<SplitPayslipsCommand, PayslipBatchDto>
{
    private const int MaxPages = 2000;

    /// <inheritdoc/>
    public Task<PayslipBatchDto> Handle(SplitPayslipsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayslipBatchDto> HandleCoreAsync(SplitPayslipsCommand request, CancellationToken cancellationToken)
    {
        await payslips.RequireSensitiveAsync(cancellationToken).ConfigureAwait(false);
        var file = request.File!;
        var texts = splitter.ReadPageTexts(file.Content);
        if (texts is null || texts.Count == 0 || texts.Count > MaxPages)
        {
            throw HrErrors.PayslipUnreadable();
        }

        var people = await employees.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var keys = people.Select(x => new PayslipEmployeeKey(x.Id, dossiers.Reveal(x.SwissAhvNumber), dossiers.Reveal(x.ItalianCodiceFiscale), x.EmployeeNumber)).ToList();
        var plan = PayslipMatcher.Plan(texts, keys);
        var batch = new PayslipSplitBatch
        {
            LegalEntityId = request.LegalEntityId.Or(fallback: null),
            UploadedByUserId = currentUser.UserId,
            OriginalFilename = DocumentFileRules.NameOf(file.FileName),
            DocumentType = request.DocumentType.Or(fallback: null) is { Length: > 0 } type ? type : "Payslip_Cedolino",
            PeriodYear = request.PeriodYear.Or(fallback: null) ?? dossiers.Today.Year,
            PeriodMonth = request.PeriodMonth.Or(fallback: null),
            TotalPages = texts.Count,
            MatchedPages = texts.Count - plan.Unmatched.Count,
        };
        batch.SourcePath = $"{tenants.TenantId:N}/payslips/{batch.Id:N}.pdf";
        payslips.SetUnmatched(batch, plan.Unmatched);

        var stored = new List<string>();
        try
        {
            await store.SaveAsync(batch.SourcePath, file.Content, cancellationToken).ConfigureAwait(false);
            stored.Add(batch.SourcePath);
            await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
            var documents = new List<DocumentDelivery>();
            foreach (var group in plan.Groups)
            {
                var content = splitter.ExtractPages(file.Content, group.Pages);
                documents.Add(await publisher.PublishAsync(batch, group.EmployeeId, group.MatchedIdentifierType, content, stored, cancellationToken).ConfigureAwait(false));
            }

            var details = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["total_pages"] = batch.TotalPages,
                ["matched_pages"] = batch.MatchedPages,
                ["documents"] = documents.Count,
            };
            await audit.AppendAsync("HR_PAYSLIPS_PUBLISHED", nameof(PayslipSplitBatch), batch.Id, details, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return payslips.View(batch, documents);
        }
        catch
        {
            await publisher.DiscardAsync(stored).ConfigureAwait(false);
            throw;
        }
    }
}
