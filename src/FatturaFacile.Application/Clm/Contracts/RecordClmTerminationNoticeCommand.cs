// <copyright file="RecordClmTerminationNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Records the formal termination notice of a contract ("disdetta").
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="NoticeSentDate">The day the notice was sent.</param>
/// <param name="NoticeMethod">How the notice was sent, see "ClmNoticeMethods".</param>
/// <param name="ProtocolReference">The protocol reference, or null.</param>
/// <param name="AttachmentId">The attachment, or null.</param>
/// <param name="StrictDeadlineCheck">Whether a notice after the last valid cancellation date is refused instead of flagged late.</param>
public sealed record RecordClmTerminationNoticeCommand(
    Guid Id,
    DateOnly? NoticeSentDate,
    string? NoticeMethod,
    string? ProtocolReference,
    Guid? AttachmentId,
    bool? StrictDeadlineCheck) : ICommand<ClmContractDto>, ITransactionalRequest;
