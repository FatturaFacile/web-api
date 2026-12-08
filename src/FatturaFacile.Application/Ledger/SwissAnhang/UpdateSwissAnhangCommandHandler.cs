// <copyright file="UpdateSwissAnhangCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.SwissAnhang;

/// <summary>
/// Handles <see cref="UpdateSwissAnhangCommand"/>: an unknown fiscal year is a 404; the first save creates the notes of the year.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="notes">The notes repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSwissAnhangCommandHandler(StatementCalendar calendar, IRepository<SwissStatutoryNote> notes, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSwissAnhangCommand, SwissAnhangDto>
{
    /// <inheritdoc/>
    public Task<SwissAnhangDto> Handle(UpdateSwissAnhangCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SwissStatutoryNote note, UpdateSwissAnhangCommand command)
    {
        if (command.FteBand.HasValue)
        {
            note.SetFteBand(command.FteBand.Value);
        }

        if (command.ValuationPrinciples.HasValue)
        {
            note.SetValuationPrinciples(command.ValuationPrinciples.Value);
        }

        if (command.PledgedAssetsAmount.HasValue)
        {
            note.SetPledgedAssetsAmount(command.PledgedAssetsAmount.Value);
        }

        if (command.PledgedAssetsDetails.HasValue)
        {
            note.SetPledgedAssetsDetails(command.PledgedAssetsDetails.Value);
        }

        if (command.LeasingCommitmentsAmount.HasValue)
        {
            note.SetLeasingCommitmentsAmount(command.LeasingCommitmentsAmount.Value);
        }

        if (command.LeasingCommitmentsDetails.HasValue)
        {
            note.SetLeasingCommitmentsDetails(command.LeasingCommitmentsDetails.Value);
        }

        if (command.PensionFundLiabilitiesAmount.HasValue)
        {
            note.SetPensionFundLiabilitiesAmount(command.PensionFundLiabilitiesAmount.Value);
        }

        if (command.PensionFundLiabilitiesDetails.HasValue)
        {
            note.SetPensionFundLiabilitiesDetails(command.PensionFundLiabilitiesDetails.Value);
        }

        if (command.FireInsuranceValues.HasValue)
        {
            note.SetFireInsuranceValues(command.FireInsuranceValues.Value?.GetRawText());
        }

        if (command.SubsequentEvents.HasValue)
        {
            note.SetSubsequentEvents(command.SubsequentEvents.Value);
        }

        if (command.AuditorFeesAudit.HasValue)
        {
            note.SetAuditorFeesAudit(command.AuditorFeesAudit.Value);
        }

        if (command.AuditorFeesOther.HasValue)
        {
            note.SetAuditorFeesOther(command.AuditorFeesOther.Value);
        }

        if (command.ExtraDisclosures.HasValue)
        {
            note.SetExtraDisclosures(command.ExtraDisclosures.Value?.GetRawText());
        }
    }

    private async Task<SwissAnhangDto> HandleCoreAsync(UpdateSwissAnhangCommand command, CancellationToken cancellationToken)
    {
        var year = await calendar.YearAsync(command.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var yearId = year.Id;
        var existing = (await notes.ListAsync(n => n.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var note = existing ?? new SwissStatutoryNote(yearId);
        Apply(note, command);
        if (existing is null)
        {
            await notes.AddAsync(note, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            notes.Update(note);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissAnhangDto.From(note);
    }
}
