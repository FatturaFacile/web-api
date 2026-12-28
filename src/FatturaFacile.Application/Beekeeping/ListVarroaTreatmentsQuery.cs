// <copyright file="ListVarroaTreatmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The treatment register, latest first, optionally of one apiary or year.
/// </summary>
/// <param name="ApiaryId">The apiary filter.</param>
/// <param name="Year">The year filter.</param>
public sealed record ListVarroaTreatmentsQuery(string? ApiaryId, string? Year) : IQuery<IReadOnlyList<VarroaTreatmentDto>>;
