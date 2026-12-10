// <copyright file="UpdateClmContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="UpdateClmContractCommand"/>: a terminated or expired contract cannot be changed; the notice deadline
/// is calculated again and a version records what the change did.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="clauseWriter">The clause writer.</param>
/// <param name="recorder">The version recorder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateClmContractCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    ClmClauseWriter clauseWriter,
    ClmVersionRecorder recorder,
    ClmPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateClmContractCommand, ClmContractDto>
{
    /// <inheritdoc/>
    public Task<ClmContractDto> Handle(UpdateClmContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Summary(ClmContractAgreement contract) =>
        new(StringComparer.Ordinal)
        {
            ["title"] = contract.Title,
            ["initial_end_date"] = Date(contract.InitialEndDate),
            ["termination_notice_days"] = contract.TerminationNoticeDays,
            ["last_valid_cancellation_date"] = Date(contract.LastValidCancellationDate),
            ["total_contract_value"] = contract.TotalContractValue.ToString("0.0000", CultureInfo.InvariantCulture),
            ["indexation_rule"] = contract.IndexationRule,
            ["status"] = contract.Status,
        };

    private static string? Date(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static ClmContractTerms Merge(ClmContractAgreement contract, UpdateClmContractCommand command) =>
        new(
            command.LegalEntityId.Or(contract.LegalEntityId),
            contract.ContractNumber,
            command.Title.Value ?? contract.Title,
            command.Description.Or(contract.Description),
            command.CounterpartyType.Value ?? contract.CounterpartyType,
            command.CounterpartyId.Or(contract.CounterpartyId),
            command.CounterpartyName.Or(contract.CounterpartyName),
            command.Category.Value ?? contract.Category,
            command.EffectiveDate.Value ?? contract.EffectiveDate,
            command.InitialEndDate.Or(contract.InitialEndDate),
            command.RenewalType.Value ?? contract.RenewalType,
            command.RenewalTermMonths.Or(contract.RenewalTermMonths),
            command.TerminationNoticeDays.Value ?? contract.TerminationNoticeDays,
            command.TotalContractValue.Value ?? contract.TotalContractValue,
            command.Currency.Value ?? contract.Currency,
            command.IndexationRule.Value ?? contract.IndexationRule,
            command.IndexationPercentage.Or(contract.IndexationPercentage),
            command.NextIndexationDate.Or(contract.NextIndexationDate),
            command.GoverningLaw.Value ?? contract.GoverningLaw,
            command.OwnerUserId.Or(contract.OwnerUserId),
            command.RequiresDoubleSignatureArt1341.Value ?? contract.RequiresDoubleSignatureArt1341,
            contract.MetadataJson);

    private async Task<ClmContractDto> HandleCoreAsync(UpdateClmContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!ClmContractStatuses.CanBeEdited(contract.Status))
        {
            throw ClmErrors.ClosedContract();
        }

        var before = Summary(contract);
        var terms = Merge(contract, command);
        if (command.Clauses.Value is { } inputs)
        {
            var clauses = ClmClauseWriter.FromInputs(inputs, firstPosition: 1, customByDefault: true);
            await clauseWriter.ClearAsync(contract.Id, cancellationToken).ConfigureAwait(false);
            await clauseWriter.AddAsync(contract.Id, clauses, cancellationToken).ConfigureAwait(false);
            terms = terms with { RequiresDoubleSignatureArt1341 = clauses.Any(c => c.IsOnerousArt1341) || (command.RequiresDoubleSignatureArt1341.Value ?? false) };
        }

        contract.ApplyTerms(terms);
        if (command.Status.Value is { } status)
        {
            contract.ChangeStatus(status);
        }

        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await recorder.RecordAsync(contract, command.ChangeSummary.Value ?? "Contract agreement updated", new { before, after = Summary(contract) }, documentFileId: null, cancellationToken).ConfigureAwait(false);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, cancellationToken).ConfigureAwait(false);
    }
}
