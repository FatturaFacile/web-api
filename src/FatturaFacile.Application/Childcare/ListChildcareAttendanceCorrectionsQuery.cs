// <copyright file="ListChildcareAttendanceCorrectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the corrections of an attendance, oldest first.</summary>
/// <param name="Id">The attendance.</param>
public sealed record ListChildcareAttendanceCorrectionsQuery(Guid Id) : IRequest<IReadOnlyList<ChildcareAttendanceCorrectionDto>>;
