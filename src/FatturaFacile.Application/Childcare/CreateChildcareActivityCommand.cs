// <copyright file="CreateChildcareActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Creates an activity.</summary>
/// <param name="Name">The name.</param>
/// <param name="Weekday">ISO weekday, 1 (Monday) to 7.</param>
/// <param name="StartsAt">Start, HH:mm.</param>
/// <param name="EndsAt">End, HH:mm.</param>
/// <param name="Capacity">The capacity; 0 means no limit.</param>
/// <param name="MonthlyFee">The monthly fee.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
public sealed record CreateChildcareActivityCommand(string? Name, int? Weekday, string? StartsAt, string? EndsAt, int? Capacity, decimal? MonthlyFee, decimal? TaxRate) : IRequest<ChildcareActivityDto>;
