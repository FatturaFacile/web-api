// <copyright file="ListShiftsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Lists the shifts of the signed-in user, or of another employee for the administrators of the attendance (Laravel
/// "MobileWorkforceController@shifts"). Without a window it reads this week and the next three.
/// </summary>
/// <param name="From">The start of the window.</param>
/// <param name="To">The end of the window, not before the start.</param>
/// <param name="UserId">The employee, when not the signed-in user.</param>
public sealed record ListShiftsQuery(DateTime? From, DateTime? To, Guid? UserId) : IQuery<IReadOnlyList<ShiftDto>>;
