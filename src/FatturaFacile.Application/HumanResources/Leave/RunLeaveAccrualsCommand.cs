// <copyright file="RunLeaveAccrualsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Accrues every balance of a year for one month; a second run of the same month changes nothing.</summary>
public sealed record RunLeaveAccrualsCommand : ICommand<LeaveAccrualsDto>, ITransactionalRequest
{
    /// <summary>Gets the year; the current one when not sent.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the month; the current one when not sent or out of range.</summary>
    public Optional<int?> Month { get; init; }
}
