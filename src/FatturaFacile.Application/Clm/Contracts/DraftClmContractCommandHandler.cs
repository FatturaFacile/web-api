// <copyright file="DraftClmContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="DraftClmContractCommand"/>: the contract starts as a draft with its clauses and its first version; it
/// needs the second signature of Articles 1341 and 1342 as soon as one clause is onerous.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="numbers">The contract number generator.</param>
/// <param name="clauseWriter">The clause writer.</param>
/// <param name="recorder">The version recorder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DraftClmContractCommandHandler(
    IRepository<ClmContractAgreement> contracts,
    ClmContractNumbers numbers,
    ClmClauseWriter clauseWriter,
    ClmVersionRecorder recorder,
    ClmPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<DraftClmContractCommand, ClmContractDto>
{
    /// <inheritdoc/>
    public Task<ClmContractDto> Handle(DraftClmContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmContractDto> HandleCoreAsync(DraftClmContractCommand command, CancellationToken cancellationToken)
    {
        var effectiveDate = command.EffectiveDate.Value!.Value;
        var clauses = (await clauseWriter.FromTemplatesAsync(ClmValidation.ParseUuids(command.ClauseTemplateIds.Value), firstPosition: 1, cancellationToken).ConfigureAwait(false)).ToList();
        clauses.AddRange(ClmClauseWriter.FromInputs(command.CustomClauses.Value ?? [], clauses.Count + 1, customByDefault: true));
        var requiresDouble = (command.RequiresDoubleSignatureArt1341.Value ?? false) || clauses.Exists(c => c.IsOnerousArt1341);
        var number = command.ContractNumber.Value ?? await numbers.NextAsync(effectiveDate, cancellationToken).ConfigureAwait(false);
        var contract = new ClmContractAgreement(new ClmContractTerms(
            command.LegalEntityId.Value,
            number,
            command.Title.Value!,
            command.Description.Value,
            command.CounterpartyType.Value!,
            command.CounterpartyId.Value,
            command.CounterpartyName.Value,
            command.Category.Value!,
            effectiveDate,
            command.InitialEndDate.Value,
            command.RenewalType.Value!,
            command.RenewalTermMonths.Value,
            command.TerminationNoticeDays.Value!.Value,
            command.TotalContractValue.Value!.Value,
            command.Currency.Value!,
            command.IndexationRule.Value!,
            command.IndexationPercentage.Value,
            command.NextIndexationDate.Value,
            command.GoverningLaw.Value!,
            command.OwnerUserId.Value ?? currentUser.UserId,
            requiresDouble,
            command.Metadata.Value));
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        await clauseWriter.AddAsync(contract.Id, clauses, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await recorder.RecordAsync(contract, "Initial draft created from template", new { action = "draft_created" }, documentFileId: null, cancellationToken).ConfigureAwait(false);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, cancellationToken).ConfigureAwait(false);
    }
}
