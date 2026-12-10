// <copyright file="CreateShiftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Plans a shift of an employee (Laravel "MobileWorkforceController@storeShift").
/// </summary>
/// <param name="UserId">The employee, a member of the company.</param>
/// <param name="WorkSiteId">The work site of the company, when the shift has one.</param>
/// <param name="StartsAt">When the shift starts.</param>
/// <param name="EndsAt">When the shift ends, after the start.</param>
/// <param name="ShiftType">The kind of the shift; regular when empty.</param>
/// <param name="Notes">The notes, 500 characters at most.</param>
public sealed record CreateShiftCommand(Guid? UserId, Guid? WorkSiteId, DateTime? StartsAt, DateTime? EndsAt, string? ShiftType, string? Notes)
    : ICommand<ShiftDto>, ITransactionalRequest;
