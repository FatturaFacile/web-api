// <copyright file="GetComplaintQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Reads a complaint.</summary>
/// <param name="Id">The complaint.</param>
public sealed record GetComplaintQuery(Guid Id) : IRequest<ComplaintDto>;
