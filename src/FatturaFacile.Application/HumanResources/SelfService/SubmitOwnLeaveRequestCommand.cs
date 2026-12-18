// <copyright file="SubmitOwnLeaveRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Reserves the hours and opens a leave request for the own employee.</summary>
public sealed record SubmitOwnLeaveRequestCommand : ICommand<LeaveRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the leave type.</summary>
    public Optional<Guid?> LeaveTypeId { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public Optional<decimal?> TotalHours { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the medical certificate reference.</summary>
    public Optional<string?> MedicalCertificateRef { get; init; }
}
