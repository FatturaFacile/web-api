// <copyright file="GetChildcareRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the monthly register.</summary>
/// <param name="Month">The month, yyyy-MM.</param>
/// <param name="GroupId">Only this group.</param>
public sealed record GetChildcareRegisterQuery(string? Month, Guid? GroupId) : IRequest<ChildcareRegisterDto>;
