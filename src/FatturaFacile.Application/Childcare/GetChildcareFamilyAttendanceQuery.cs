// <copyright file="GetChildcareFamilyAttendanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the attendance of a child of the guardian in a month.</summary>
/// <param name="Token">The personal token of the guardian.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Month">The month, yyyy-MM.</param>
public sealed record GetChildcareFamilyAttendanceQuery(string? Token, Guid ChildId, string? Month) : IRequest<IReadOnlyList<ChildcareFamilyAttendanceDto>>;
