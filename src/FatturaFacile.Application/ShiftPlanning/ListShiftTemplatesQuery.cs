// <copyright file="ListShiftTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the shift templates of the company, by start time and code.</summary>
public sealed record ListShiftTemplatesQuery : IRequest<IReadOnlyList<RosterTemplateDto>>;
