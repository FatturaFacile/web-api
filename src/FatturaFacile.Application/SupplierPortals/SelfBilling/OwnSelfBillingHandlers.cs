// <copyright file="OwnSelfBillingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The self-billing of the signed-in supplier: its own agreements (never drafts) and the issued documents only. A record
/// of another supplier is not found.
/// </summary>
/// <param name="store">The records.</param>
/// <param name="agreements">The acceptance.</param>
/// <param name="files">The stored files.</param>
/// <param name="sessions">The supplier sessions.</param>
/// <param name="context">The unit of work.</param>
public sealed class OwnSelfBillingHandlers(
    SelfBillingStore store,
    SelfBillingAgreements agreements,
    SelfBillingFiles files,
    SupplierPortalSessions sessions,
    SupplierPortalContext context) :
    IRequestHandler<ListOwnSelfBillingAgreementsQuery, IReadOnlyList<PortalSelfBillingAgreementDto>>,
    IRequestHandler<GetOwnSelfBillingAgreementQuery, PortalSelfBillingAgreementDto>,
    IRequestHandler<AcceptOwnSelfBillingAgreementCommand, PortalSelfBillingAgreementDto>,
    IRequestHandler<ListOwnSelfBillingDocumentsQuery, IReadOnlyList<PortalSelfBillingDocumentDto>>,
    IRequestHandler<GetOwnSelfBillingDocumentQuery, PortalSelfBillingDocumentDto>,
    IRequestHandler<DownloadOwnSelfBillingDocumentQuery, RfqFile>
{
    /// <summary>The longest list of documents.</summary>
    private const int DocumentLimit = 200;

    /// <inheritdoc />
    public Task<IReadOnlyList<PortalSelfBillingAgreementDto>> Handle(ListOwnSelfBillingAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AgreementsAsync(request.Token, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PortalSelfBillingAgreementDto> Handle(GetOwnSelfBillingAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AgreementAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PortalSelfBillingAgreementDto> Handle(AcceptOwnSelfBillingAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AcceptAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PortalSelfBillingDocumentDto>> Handle(ListOwnSelfBillingDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DocumentsAsync(request.Token, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PortalSelfBillingDocumentDto> Handle(GetOwnSelfBillingDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DocumentAsync(request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<RfqFile> Handle(DownloadOwnSelfBillingDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DownloadAsync(request, cancellationToken);
    }

    private async Task<Guid> SupplierIdAsync(string? token, CancellationToken cancellationToken) =>
        (await sessions.ResolveAsync(token, cancellationToken).ConfigureAwait(false)).Supplier.Id;

    private async Task<SelfBillingAgreement> OwnAgreementAsync(Guid supplierId, Guid id, CancellationToken cancellationToken)
    {
        var agreement = await store.RequireAgreementAsync(id, cancellationToken).ConfigureAwait(false);
        return agreement.SupplierId == supplierId && !string.Equals(agreement.Status, SelfBillingVocabulary.Draft, StringComparison.Ordinal)
            ? agreement
            : throw SupplierPortalErrors.Missing("self_billing_agreement");
    }

    private async Task<SelfBillingRun> OwnRunAsync(Guid supplierId, Guid id, CancellationToken cancellationToken)
    {
        var run = await store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false);
        return run.SupplierId == supplierId && string.Equals(run.Status, SelfBillingVocabulary.Issued, StringComparison.Ordinal)
            ? run
            : throw SupplierPortalErrors.Missing("self_billing_run");
    }

    private async Task<IReadOnlyList<PortalSelfBillingAgreementDto>> AgreementsAsync(string? token, CancellationToken cancellationToken)
    {
        var supplierId = await SupplierIdAsync(token, cancellationToken).ConfigureAwait(false);
        var own = await store.Agreements.ListAsync(a => a.SupplierId == supplierId && a.Status != SelfBillingVocabulary.Draft, cancellationToken).ConfigureAwait(false);
        return [.. own.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id).Select(SelfBillingMapper.PortalAgreement)];
    }

    private async Task<PortalSelfBillingAgreementDto> AgreementAsync(GetOwnSelfBillingAgreementQuery request, CancellationToken cancellationToken)
    {
        var supplierId = await SupplierIdAsync(request.Token, cancellationToken).ConfigureAwait(false);
        return SelfBillingMapper.PortalAgreement(await OwnAgreementAsync(supplierId, request.Id, cancellationToken).ConfigureAwait(false));
    }

    private async Task<PortalSelfBillingAgreementDto> AcceptAsync(AcceptOwnSelfBillingAgreementCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var agreement = await OwnAgreementAsync(identity.Supplier.Id, request.Id, cancellationToken).ConfigureAwait(false);
        await agreements.AcceptElectronicallyAsync(agreement, identity, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SelfBillingMapper.PortalAgreement(agreement);
    }

    private async Task<Dictionary<Guid, string>> NumbersAsync(IReadOnlyList<SelfBillingRun> runs, CancellationToken cancellationToken)
    {
        var ids = runs.Select(r => r.AgreementId).Distinct().ToList();
        return (await store.Agreements.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.AgreementNumber);
    }

    private async Task<IReadOnlyList<PortalSelfBillingDocumentDto>> DocumentsAsync(string? token, CancellationToken cancellationToken)
    {
        var supplierId = await SupplierIdAsync(token, cancellationToken).ConfigureAwait(false);
        var all = await store.Runs.ListAsync(r => r.SupplierId == supplierId && r.Status == SelfBillingVocabulary.Issued, cancellationToken).ConfigureAwait(false);
        var issued = all.OrderByDescending(r => r.IssuedAt).ThenByDescending(r => r.Id).Take(DocumentLimit).ToList();
        var numbers = await NumbersAsync(issued, cancellationToken).ConfigureAwait(false);
        return [.. issued.Select(r => SelfBillingMapper.PortalDocument(r, numbers.GetValueOrDefault(r.AgreementId), lines: null))];
    }

    private async Task<PortalSelfBillingDocumentDto> DocumentAsync(GetOwnSelfBillingDocumentQuery request, CancellationToken cancellationToken)
    {
        var supplierId = await SupplierIdAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var run = await OwnRunAsync(supplierId, request.Id, cancellationToken).ConfigureAwait(false);
        var id = run.Id;
        var lines = await store.Lines.ListAsync(l => l.RunId == id, cancellationToken).ConfigureAwait(false);
        var numbers = await NumbersAsync([run], cancellationToken).ConfigureAwait(false);
        return SelfBillingMapper.PortalDocument(run, numbers.GetValueOrDefault(run.AgreementId), lines);
    }

    private async Task<RfqFile> DownloadAsync(DownloadOwnSelfBillingDocumentQuery request, CancellationToken cancellationToken)
    {
        var supplierId = await SupplierIdAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var run = await OwnRunAsync(supplierId, request.Id, cancellationToken).ConfigureAwait(false);
        var path = request.Format switch
        {
            "xml" => run.XmlPath,
            "pdf" => run.PdfPath,
            _ => null,
        };
        var content = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("self_billing_document");
        return new RfqFile(SelfBillingFiles.FileName(run, request.Format), SelfBillingFiles.ContentType(request.Format)!, content);
    }
}
