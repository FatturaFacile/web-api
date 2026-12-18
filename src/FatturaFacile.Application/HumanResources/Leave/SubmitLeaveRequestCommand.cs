// <copyright file="SubmitLeaveRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Reserves the hours and opens a leave request.</summary>
public sealed record SubmitLeaveRequestCommand : ICommand<LeaveRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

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
