// <copyright file="SelfBillingRunHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The billing runs of the company.</summary>
/// <param name="store">The records.</param>
/// <param name="runs">The steps of the runs.</param>
/// <param name="files">The stored files.</param>
/// <param name="gate">Who may issue.</param>
/// <param name="context">The paging.</param>
public sealed class SelfBillingRunHandlers(
    SelfBillingStore store,
    SelfBillingRuns runs,
    SelfBillingFiles files,
    SupplierPortalGate gate,
    SupplierPortalContext context) :
    IRequestHandler<ListSelfBillingRunsQuery, GridPagedResult<SelfBillingRunDto>>,
    IRequestHandler<PreviewSelfBillingRunQuery, SelfBillingRunPreviewDto>,
    IRequestHandler<CreateSelfBillingRunCommand, SelfBillingRunDto>,
    IRequestHandler<GetSelfBillingRunQuery, SelfBillingRunDto>,
    IRequestHandler<ActOnSelfBillingRunCommand, SelfBillingRunDto>,
    IRequestHandler<ListSelfBillingRunHistoryQuery, IReadOnlyList<SelfBillingEventDto>>,
    IRequestHandler<DownloadSelfBillingRunQuery, RfqFile>
{
    /// <inheritdoc />
    public Task<GridPagedResult<SelfBillingRunDto>> Handle(ListSelfBillingRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingRunPreviewDto> Handle(PreviewSelfBillingRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return runs.PreviewAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingRunDto> Handle(CreateSelfBillingRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingRunDto> Handle(GetSelfBillingRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingRunDto> Handle(ActOnSelfBillingRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ActAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SelfBillingEventDto>> Handle(ListSelfBillingRunHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HistoryAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<RfqFile> Handle(DownloadSelfBillingRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DownloadAsync(request, cancellationToken);
    }

    private async Task<SelfBillingRunDto> ViewAsync(SelfBillingRun run, CancellationToken cancellationToken)
    {
        var id = run.Id;
        var agreement = await store.Agreements.GetByIdAsync(run.AgreementId, cancellationToken).ConfigureAwait(false);
        var supplier = await store.Suppliers.GetByIdAsync(run.SupplierId, cancellationToken).ConfigureAwait(false);
        var lines = await store.Lines.ListAsync(l => l.RunId == id, cancellationToken).ConfigureAwait(false);
        return SelfBillingMapper.Run(run, agreement?.AgreementNumber, supplier?.CompanyName, lines);
    }

    private Task<GridPagedResult<SelfBillingRunDto>> ListAsync(ListSelfBillingRunsQuery request, CancellationToken cancellationToken)
    {
        var query = store.Runs.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(r => r.Status == request.Status);
        }

        if (request.AgreementId is { } agreementId)
        {
            query = query.Where(r => r.AgreementId == agreementId);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(r => r.SupplierId == supplierId);
        }

        return context.Paging
            .PageAsync<SelfBillingRun, SelfBillingRunDto>(
                query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id),
                request.Page,
                request.PerPage,
                async rows =>
                {
                    var agreementIds = rows.Select(r => r.AgreementId).Distinct().ToList();
                    var supplierIds = rows.Select(r => r.SupplierId).Distinct().ToList();
                    var numbers = (await store.Agreements.ListAsync(a => agreementIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.AgreementNumber);
                    var names = (await store.Suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
                    return rows.Select(r => SelfBillingMapper.Run(r, numbers.GetValueOrDefault(r.AgreementId), names.GetValueOrDefault(r.SupplierId), lines: null)).ToList();
                },
                cancellationToken);
    }

    private async Task<SelfBillingRunDto> CreateAsync(CreateSelfBillingRunCommand request, CancellationToken cancellationToken) =>
        await ViewAsync(await runs.CreateAsync(request.Input, SelfBillingVocabulary.Manual, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<SelfBillingRunDto> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await ViewAsync(await store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<SelfBillingRunDto> ActAsync(ActOnSelfBillingRunCommand request, CancellationToken cancellationToken)
    {
        if (request.Step is not ("generate" or "regenerate"))
        {
            await gate.RequireSelfBillingIssueAsync(cancellationToken).ConfigureAwait(false);
        }

        var run = request.Step switch
        {
            "generate" => await runs.GenerateAsync(request.Id, regenerate: false, cancellationToken).ConfigureAwait(false),
            "regenerate" => await runs.GenerateAsync(request.Id, regenerate: true, cancellationToken).ConfigureAwait(false),
            "issue" => await runs.IssueAsync(request.Id, cancellationToken).ConfigureAwait(false),
            "cancel" => await runs.CancelAsync(request.Id, request.Reason!, cancellationToken).ConfigureAwait(false),
            _ => await runs.RecordOutcomeAsync(request.Id, request.Outcome!, request.Message, cancellationToken).ConfigureAwait(false),
        };
        return await ViewAsync(run, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<SelfBillingEventDto>> HistoryAsync(Guid id, CancellationToken cancellationToken)
    {
        _ = await store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false);
        var events = await store.Events.ListAsync(e => e.SubjectType == SelfBillingVocabulary.RunSubject && e.SubjectId == id, cancellationToken).ConfigureAwait(false);
        return [.. events.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).Select(SelfBillingMapper.Event)];
    }

    private async Task<RfqFile> DownloadAsync(DownloadSelfBillingRunQuery request, CancellationToken cancellationToken)
    {
        var run = await store.RequireRunAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var path = request.Format switch
        {
            "xml" => run.XmlPath,
            "pdf" => run.PdfPath,
            "json" => run.JsonPath,
            _ => null,
        };
        var content = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("self_billing_document");
        return new RfqFile(SelfBillingFiles.FileName(run, request.Format), SelfBillingFiles.ContentType(request.Format)!, content);
    }
}
