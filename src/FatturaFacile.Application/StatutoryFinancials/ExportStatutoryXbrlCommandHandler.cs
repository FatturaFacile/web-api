// <copyright file="ExportStatutoryXbrlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="ExportStatutoryXbrlCommand"/>. An instance without errors validates the dossier.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="sources">The XBRL sources.</param>
/// <param name="deposits">The deposit packages.</param>
/// <param name="translator">The dictionary.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportStatutoryXbrlCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    DossierAccess access,
    XbrlSources sources,
    DepositPackages deposits,
    ITranslator translator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportStatutoryXbrlCommand, StatutoryPackageDto>
{
    /// <inheritdoc/>
    public Task<StatutoryPackageDto> Handle(ExportStatutoryXbrlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatutoryPackageDto> HandleCoreAsync(ExportStatutoryXbrlCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var source = await sources.ReadAsync(dossier, cancellationToken).ConfigureAwait(false);
        var bundle = StatementStore.Read(dossier);
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var strategy = StatutoryStandards.For(dossier.AccountingStandard);
        var instance = XbrlInstanceBuilder.Build(source);
        var report = XbrlValidator.Validate(
            instance,
            source,
            bundle,
            StatutoryJson.Read<CashFlowStatementDto>(dossier.CashFlowJson),
            strategy.NoteStructure(dossier.AccountingStandard).Sections.Count > 0,
            texts,
            clock.UtcNow);
        var fileName = ArtifactNames.File("xbrl", dossier.AccountingStandard, source.Year.YearCode);
        var artifact = await deposits
            .StoreAsync(dossier, StatutoryArtifactKinds.XbrlInstance, fileName, ArtifactVerifier.XmlMimeType, instance, cancellationToken)
            .ConfigureAwait(false);
        var package = await deposits.EnsureAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        package.XbrlArtifactId = artifact.Id;
        package.ValidationReportJson = StatutoryJson.Write(report);
        package.ValidationStatus = report.Status;
        package.ExportedAt = clock.UtcNow;

        if (string.Equals(report.Status, StatutoryVocabulary.ValidationInvalid, StringComparison.Ordinal))
        {
            DossierValidation.Invalidate(dossier);
        }
        else
        {
            dossier.Status = StatutoryVocabulary.Validated;
            dossier.ValidatedAt = clock.UtcNow;
        }

        dossier.ValidationStatus = report.Status;
        dossier.XbrlArtifactId = artifact.Id;
        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DepositPackages.View(dossier, package)!;
    }
}
