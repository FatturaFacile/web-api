// <copyright file="ListTechnicalErrorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Searches the technical errors.</summary>
/// <param name="TraceId">The trace.</param>
/// <param name="ServiceComponent">The component.</param>
/// <param name="Severity">The severity.</param>
/// <param name="From">The start.</param>
/// <param name="To">The end.</param>
/// <param name="Bucket">"hour" (default) or "day".</param>
/// <param name="Paging">The page.</param>
public sealed record ListTechnicalErrorsQuery(string? TraceId, string? ServiceComponent, string? Severity, string? From, string? To, string? Bucket, SiemPaging Paging) : IRequest<TechnicalErrorPage>;
