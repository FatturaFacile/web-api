// <copyright file="RecordClmTerminationNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="RecordClmTerminationNoticeCommand"/>: only an active contract or one waiting for signature can receive a
/// notice; a notice after the last valid cancellation date is flagged late, or refused in strict mode.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="recorder">The version recorder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordClmTerminationNoticeCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    ClmVersionRecorder recorder,
    ClmPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordClmTerminationNoticeCommand, ClmContractDto>
{
    /// <inheritdoc/>
    public Task<ClmContractDto> Handle(RecordClmTerminationNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmContractDto> HandleCoreAsync(RecordClmTerminationNoticeCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!ClmContractStatuses.CanReceiveNotice(contract.Status))
        {
            throw ClmErrors.InvalidStatusForNotice();
        }

        var noticeDate = command.NoticeSentDate!.Value;
        var deadline = contract.LastValidCancellationDate;
        var isLate = deadline is { } limit && noticeDate > limit;
        if (command.StrictDeadlineCheck == true && isLate)
        {
            throw ClmErrors.NoticeAfterDeadline(deadline!.Value);
        }

        contract.RecordTerminationNotice(noticeDate, command.NoticeMethod!, command.ProtocolReference, command.AttachmentId, isLate);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await recorder.RecordAsync(
            contract,
            isLate ? "Termination notice recorded (after cancellation deadline)" : "Termination notice recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["notice_sent_date"] = noticeDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["notice_method"] = command.NoticeMethod,
                ["protocol_reference"] = command.ProtocolReference,
                ["is_late_notice"] = isLate,
            },
            command.AttachmentId,
            cancellationToken).ConfigureAwait(false);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, cancellationToken).ConfigureAwait(false);
    }
}
