// <copyright file="SelfBillingAgreementHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The agreements of the company, and the sources they can bill.</summary>
/// <param name="store">The records.</param>
/// <param name="agreements">The life of the agreements.</param>
/// <param name="sources">The billable records.</param>
/// <param name="files">The signed documents.</param>
/// <param name="gate">Who may decide.</param>
/// <param name="context">The paging.</param>
public sealed class SelfBillingAgreementHandlers(
    SelfBillingStore store,
    SelfBillingAgreements agreements,
    SelfBillingSources sources,
    SelfBillingFiles files,
    SupplierPortalGate gate,
    SupplierPortalContext context) :
    IRequestHandler<ListSelfBillingAgreementsQuery, GridPagedResult<SelfBillingAgreementDto>>,
    IRequestHandler<GetSelfBillingAgreementQuery, SelfBillingAgreementDto>,
    IRequestHandler<SaveSelfBillingAgreementCommand, SelfBillingAgreementDto>,
    IRequestHandler<DeleteSelfBillingAgreementCommand, Unit>,
    IRequestHandler<ActOnSelfBillingAgreementCommand, SelfBillingAgreementDto>,
    IRequestHandler<RecordSelfBillingAcceptanceCommand, SelfBillingAgreementDto>,
    IRequestHandler<GetSelfBillingAcceptanceDocumentQuery, RfqFile>,
    IRequestHandler<ListSelfBillingAgreementHistoryQuery, IReadOnlyList<SelfBillingEventDto>>,
    IRequestHandler<ListSelfBillingSourcesQuery, IReadOnlyList<SelfBillingSourceGroupDto>>
{
    /// <inheritdoc />
    public Task<GridPagedResult<SelfBillingAgreementDto>> Handle(ListSelfBillingAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingAgreementDto> Handle(GetSelfBillingAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingAgreementDto> Handle(SaveSelfBillingAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Unit> Handle(DeleteSelfBillingAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeleteAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingAgreementDto> Handle(ActOnSelfBillingAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ActAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<SelfBillingAgreementDto> Handle(RecordSelfBillingAcceptanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AcceptanceAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<RfqFile> Handle(GetSelfBillingAcceptanceDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DocumentAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SelfBillingEventDto>> Handle(ListSelfBillingAgreementHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HistoryAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SelfBillingSourceGroupDto>> Handle(ListSelfBillingSourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SourcesAsync(request, cancellationToken);
    }

    private async Task<SelfBillingAgreementDto> ViewAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken)
    {
        var supplier = await store.Suppliers.GetByIdAsync(agreement.SupplierId, cancellationToken).ConfigureAwait(false);
        return SelfBillingMapper.Agreement(agreement, supplier?.CompanyName);
    }

    private Task<GridPagedResult<SelfBillingAgreementDto>> ListAsync(ListSelfBillingAgreementsQuery request, CancellationToken cancellationToken)
    {
        var query = store.Agreements.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(a => a.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.FiscalRegime))
        {
            query = query.Where(a => a.FiscalRegime == request.FiscalRegime);
        }

        return context.Paging
            .PageAsync<SelfBillingAgreement, SelfBillingAgreementDto>(
                query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id),
                request.Page,
                request.PerPage,
                async rows =>
                {
                    var ids = rows.Select(a => a.SupplierId).Distinct().ToList();
                    var names = (await store.Suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
                    return rows.Select(a => SelfBillingMapper.Agreement(a, names.GetValueOrDefault(a.SupplierId))).ToList();
                },
                cancellationToken);
    }

    private async Task<SelfBillingAgreementDto> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await ViewAsync(await store.RequireAgreementAsync(id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<SelfBillingAgreementDto> SaveAsync(SaveSelfBillingAgreementCommand request, CancellationToken cancellationToken) =>
        await ViewAsync(await agreements.SaveAsync(request.Id, request.Input, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<Unit> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await agreements.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }

    private async Task<SelfBillingAgreementDto> ActAsync(ActOnSelfBillingAgreementCommand request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Step, "submit", StringComparison.Ordinal))
        {
            await gate.RequireSelfBillingApprovalAsync(cancellationToken).ConfigureAwait(false);
        }

        return await ViewAsync(await agreements.ActAsync(request.Id, request.Step, request.Reason, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<SelfBillingAgreementDto> AcceptanceAsync(RecordSelfBillingAcceptanceCommand request, CancellationToken cancellationToken) =>
        await ViewAsync(await agreements.RecordAcceptanceAsync(request, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<RfqFile> DocumentAsync(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await store.RequireAgreementAsync(id, cancellationToken).ConfigureAwait(false);
        var content = await files.ReadAsync(agreement.AcceptanceDocumentPath, cancellationToken).ConfigureAwait(false)
            ?? throw SupplierPortalErrors.Missing("self_billing_document");
        var extension = Path.GetExtension(agreement.AcceptanceDocumentPath);
        var type = extension switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            _ => "image/jpeg",
        };
        return new RfqFile("acceptance-" + agreement.AgreementNumber + extension, type, content);
    }

    private async Task<IReadOnlyList<SelfBillingEventDto>> HistoryAsync(Guid id, CancellationToken cancellationToken)
    {
        _ = await store.RequireAgreementAsync(id, cancellationToken).ConfigureAwait(false);
        var events = await store.Events.ListAsync(e => e.SubjectType == SelfBillingVocabulary.AgreementSubject && e.SubjectId == id, cancellationToken).ConfigureAwait(false);
        return [.. events.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).Select(SelfBillingMapper.Event)];
    }

    private async Task<IReadOnlyList<SelfBillingSourceGroupDto>> SourcesAsync(ListSelfBillingSourcesQuery request, CancellationToken cancellationToken)
    {
        List<SelfBillingSourceGroupDto> groups = [];
        var supplierFilter = request.SupplierId;
        var agreementFilter = request.AgreementId;
        var active = await store.Agreements
            .ListAsync(a => a.Status == SelfBillingVocabulary.Active && (agreementFilter == null || a.Id == agreementFilter), cancellationToken)
            .ConfigureAwait(false);
        foreach (var agreement in active.Where(a => supplierFilter == null || a.SupplierId == supplierFilter).OrderBy(a => a.AgreementNumber, StringComparer.Ordinal))
        {
            var items = await sources.UnbilledAsync(agreement, request.From, request.To, sourceIds: null, cancellationToken).ConfigureAwait(false);
            groups.Add(new SelfBillingSourceGroupDto(agreement.Id, agreement.AgreementNumber, agreement.SupplierId, agreement.SourceType, agreement.Currency, [.. items.Select(SelfBillingMapper.Source)]));
        }

        return groups;
    }
}
