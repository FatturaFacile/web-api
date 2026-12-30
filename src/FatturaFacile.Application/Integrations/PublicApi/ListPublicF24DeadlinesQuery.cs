// <copyright file="ListPublicF24DeadlinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>The unpaid F24 forms due within a window.</summary>
/// <param name="DaysAhead">The days ahead, 60 by default.</param>
/// <param name="IncludeOverdue">Whether past dates are included, true by default.</param>
public sealed record ListPublicF24DeadlinesQuery(int? DaysAhead, bool? IncludeOverdue) : IRequest<IReadOnlyList<PublicF24DeadlineDto>>;
