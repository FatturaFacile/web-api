// <copyright file="SeedDefaultRopaTemplatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Handles <see cref="SeedDefaultRopaTemplatesCommand"/> (Laravel "RopaDefaultTemplateService::seed"). An activity or rule
/// exists when a visible row has the same code; a deleted activity is created again.
/// </summary>
/// <param name="records">The activity repository.</param>
/// <param name="rules">The retention rule repository.</param>
/// <param name="catalogue">The default catalogue.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedDefaultRopaTemplatesCommandHandler(IRepository<RopaRecord> records, IRepository<DataRetentionRule> rules, DefaultRopaCatalogue catalogue, IUnitOfWork unitOfWork)
    : IRequestHandler<SeedDefaultRopaTemplatesCommand, RopaSeedResultDto>
{
    /// <inheritdoc/>
    public Task<RopaSeedResultDto> Handle(SeedDefaultRopaTemplatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<RopaSeedResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var ropaCreated = 0;
        var ropaExisting = 0;
        var rulesCreated = 0;
        var rulesExisting = 0;
        foreach (var template in catalogue.Document.Templates)
        {
            if (await records.AnyAsync(r => r.ActivityCode == template.ActivityCode, cancellationToken).ConfigureAwait(false))
            {
                ropaExisting++;
                continue;
            }

            var record = new RopaRecord(template.ActivityCode, template.ActivityName, template.Purpose, template.LegalBasis, template.RetentionPeriodMonths);
            record.SetDataSubjectCategories(template.DataSubjectCategories);
            record.SetPersonalDataCategories(template.PersonalDataCategories);
            record.SetRecipientCategories(template.RecipientCategories);
            record.SetCrossBorderTransfers(template.CrossBorderTransfers);
            record.SetTechnicalOrganizationalMeasures(template.TechnicalOrganizationalMeasures);
            record.SetRetentionLegalReference(template.RetentionLegalReference);
            await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
            ropaCreated++;
        }

        foreach (var template in catalogue.Document.RetentionRules)
        {
            if (await rules.AnyAsync(r => r.ModuleCode == template.ModuleCode, cancellationToken).ConfigureAwait(false))
            {
                rulesExisting++;
                continue;
            }

            await rules.AddAsync(new DataRetentionRule(template.ModuleCode, template.EntityClass, template.RetentionDays, template.ActionOnExpiry, template.IsStatutoryLocked, template.LegalBasisNote), cancellationToken).ConfigureAwait(false);
            rulesCreated++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RopaSeedResultDto(ropaCreated, ropaExisting, rulesCreated, rulesExisting);
    }
}
