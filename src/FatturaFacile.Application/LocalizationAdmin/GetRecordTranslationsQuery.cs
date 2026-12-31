// <copyright file="GetRecordTranslationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Reads the translations of a record.</summary>
/// <param name="Resource">The resource.</param>
/// <param name="Id">The record.</param>
public sealed record GetRecordTranslationsQuery(string Resource, Guid Id) : IRequest<RecordTranslationsDto>;
