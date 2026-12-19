// <copyright file="GetRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Gets a leave request; the employee of the request and the managers may see it.</summary>
/// <param name="Id">The request.</param>
public sealed record GetRequestQuery(Guid Id) : IRequest<LmRequestDto>;
