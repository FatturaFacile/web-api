// <copyright file="PublishShiftsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>
/// Publishes the drafts of a period. Blocking findings of the working time rules refuse the publication unless an
/// acknowledgement reason is given.
/// </summary>
public sealed record PublishShiftsCommand : ICommand<ShiftPublicationDto>, ITransactionalRequest
{
    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> To { get; init; }

    /// <summary>Gets the department the publication is limited to.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the reason to publish despite blocking findings.</summary>
    public Optional<string?> AcknowledgementReason { get; init; }
}
