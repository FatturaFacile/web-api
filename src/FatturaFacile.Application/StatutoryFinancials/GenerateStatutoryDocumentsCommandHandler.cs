// <copyright file="GenerateStatutoryDocumentsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GenerateStatutoryDocumentsCommand"/>.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="sources">The XBRL sources, which also read the notes.</param>
/// <param name="indicators">The indicators.</param>
/// <param name="deposits">The deposit packages.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="translator">The dictionary.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateStatutoryDocumentsCommandHandler(
    DossierAccess access,
    XbrlSources sources,
    IndicatorService indicators,
    DepositPackages deposits,
    IRepository<Tenant> tenants,
    ITranslator translator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateStatutoryDocumentsCommand, PackageBundleDto>
{
    /// <inheritdoc/>
    public Task<PackageBundleDto> Handle(GenerateStatutoryDocumentsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Point(StatutoryPackage package, string kind, Guid artifactId)
    {
        switch (kind)
        {
            case StatutoryArtifactKinds.ManagementReport:
                package.ManagementReportArtifactId = artifactId;
                break;
            case StatutoryArtifactKinds.BoardMinutes:
                package.BoardMinutesArtifactId = artifactId;
                break;
            case StatutoryArtifactKinds.ShareholdersMinutes:
                package.ShareholdersMinutesArtifactId = artifactId;
                break;
            default:
                package.DossierArtifactId = artifactId;
                break;
        }
    }

    private async Task<PackageBundleDto> HandleCoreAsync(GenerateStatutoryDocumentsCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = await ContentAsync(dossier, cancellationToken).ConfigureAwait(false);
        var meeting = request.Meeting.MeetingDate is null
            ? request.Meeting with { MeetingDate = clock.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) }
            : request.Meeting;
        var package = await deposits.EnsureAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        foreach (var kind in request.Kinds.Distinct(StringComparer.Ordinal))
        {
            var bytes = DepositDocumentComposer.Write(kind, content, meeting);
            var fileName = ArtifactNames.File("pdf", kind, dossier.AccountingStandard, content.Placeholders["fiscal_year"]);
            var artifact = await deposits
                .StoreAsync(dossier, StatutoryArtifactKinds.DocumentPrefix + kind, fileName, ArtifactVerifier.PdfMimeType, bytes, cancellationToken)
                .ConfigureAwait(false);
            artifact.VerificationJson = StatutoryJson.Write(ArtifactVerifier.Verify(bytes, artifact.MimeType, artifact.Sha256, artifact.SizeBytes));
            Point(package, kind, artifact.Id);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var documents = await deposits.ArtifactsAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        return new PackageBundleDto(DepositPackages.View(dossier, package), documents);
    }

    private async Task<DocumentContent> ContentAsync(StatutoryDossier dossier, CancellationToken cancellationToken)
    {
        var source = await sources.ReadAsync(dossier, cancellationToken).ConfigureAwait(false);
        var bundle = StatementStore.Read(dossier);
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var tenant = dossier.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        var strategy = StatutoryStandards.For(dossier.AccountingStandard);
        var package = await deposits.FindAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var report = DepositPackages.View(dossier, package)?.TebeniValidationReport is null ? null : package!.ValidationReportJson;
        return new DocumentContent
        {
            Texts = texts,
            Placeholders = NotesPlaceholders.Build(dossier, bundle, source.Year, tenant),
            Scale = source.Scale,
            BalanceSheet = source.BalanceSheet,
            IncomeStatement = source.IncomeStatement,
            CashFlow = source.CashFlow,
            Italian = string.Equals(strategy.Jurisdiction, "IT", StringComparison.Ordinal),
            CashFlowLabel = strategy.CashFlowLabel,
            Notes = await sources.NotesAsync(dossier.Id, cancellationToken).ConfigureAwait(false),
            Allocation = StatutoryJson.Read<ProfitAllocationDto>(dossier.ProfitAllocationJson),
            Indicators = await indicators.ComputeAsync(dossier, new WhatIf(), cancellationToken).ConfigureAwait(false),
            Validation = StatutoryJson.Read<ValidationReportDto>(report),
        };
    }
}
