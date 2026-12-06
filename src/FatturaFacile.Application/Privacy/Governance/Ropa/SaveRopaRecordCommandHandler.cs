// <copyright file="SaveRopaRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Handles <see cref="SaveRopaRecordCommand"/>.
/// </summary>
/// <param name="records">The activity repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveRopaRecordCommandHandler(IRepository<RopaRecord> records, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveRopaRecordCommand, RopaRecordDto>
{
    /// <inheritdoc/>
    public Task<RopaRecordDto> Handle(SaveRopaRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(RopaRecord record, SaveRopaRecordCommand command)
    {
        if (command.ActivityCode.Value is { } code)
        {
            record.ChangeCode(code);
        }

        if (command.ActivityName.Value is { } name)
        {
            record.Rename(name);
        }

        if (command.Purpose.Value is { } purpose)
        {
            record.ChangePurpose(purpose);
        }

        if (command.LegalBasis.Value is { } basis)
        {
            record.ChangeLegalBasis(basis);
        }

        if (command.RetentionPeriodMonths.Value is { } months)
        {
            record.ChangeRetentionPeriod(months);
        }

        if (command.DataSubjectCategories.HasValue)
        {
            record.SetDataSubjectCategories(command.DataSubjectCategories.Value ?? []);
        }

        if (command.PersonalDataCategories.HasValue)
        {
            record.SetPersonalDataCategories(command.PersonalDataCategories.Value ?? []);
        }

        if (command.RecipientCategories.HasValue)
        {
            record.SetRecipientCategories(command.RecipientCategories.Value ?? []);
        }

        if (command.TechnicalOrganizationalMeasures.HasValue)
        {
            record.SetTechnicalOrganizationalMeasures(command.TechnicalOrganizationalMeasures.Value ?? []);
        }

        if (command.CrossBorderTransfers.HasValue)
        {
            record.SetCrossBorderTransfers((command.CrossBorderTransfers.Value ?? []).Select(t => new RopaCrossBorderTransfer(t.CountryCode!, t.AdequacyDecision!.Value, t.SafeguardMechanism!)));
        }

        if (command.RetentionLegalReference.HasValue)
        {
            record.SetRetentionLegalReference(command.RetentionLegalReference.Value);
        }

        if (command.IsActive.Value is { } active)
        {
            record.SetActive(active);
        }
    }

    private async Task<RopaRecordDto> HandleCoreAsync(SaveRopaRecordCommand command, CancellationToken cancellationToken)
    {
        RopaRecord record;
        if (command.Id is { } id)
        {
            record = await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(RopaRecord), id);
            Apply(record, command);
            records.Update(record);
        }
        else
        {
            record = new RopaRecord(command.ActivityCode.Value!, command.ActivityName.Value!, command.Purpose.Value!, command.LegalBasis.Value!, command.RetentionPeriodMonths.Value!.Value);
            Apply(record, command);
            await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RopaRecordDto>(record);
    }
}
