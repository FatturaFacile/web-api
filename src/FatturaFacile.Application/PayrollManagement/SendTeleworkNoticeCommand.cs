// <copyright file="SendTeleworkNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Records a notice to a frontier worker whose teleworking ratio reached the warning level of the year.</summary>
public sealed record SendTeleworkNoticeCommand : ICommand<FrontierNoticeDto>, ITransactionalRequest
{
    /// <summary>The longest message.</summary>
    public const int MaximumMessageLength = 500;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the message of the sender.</summary>
    public Optional<string?> Message { get; init; }
}
