// <copyright file="ReceiveDataSubjectRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Registers a request of a data subject; it is due one month after receipt.</summary>
/// <param name="Kind">The right exercised.</param>
/// <param name="MemberId">The person of the registry.</param>
/// <param name="RequesterName">The requester.</param>
/// <param name="RequesterContact">How to answer.</param>
/// <param name="Details">The details.</param>
/// <param name="ReceivedAt">When it arrived; now when omitted.</param>
public sealed record ReceiveDataSubjectRequestCommand(string? Kind, Guid? MemberId, string? RequesterName, string? RequesterContact, string? Details, DateTimeOffset? ReceivedAt)
    : IRequest<DataSubjectRequestDto>;
