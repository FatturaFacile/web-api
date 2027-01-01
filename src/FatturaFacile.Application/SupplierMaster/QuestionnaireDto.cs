// <copyright file="QuestionnaireDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A questionnaire.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Version">The version.</param>
/// <param name="TitleKey">The title key.</param>
public sealed record QuestionnaireDto(Guid Id, string Code, int Version, string TitleKey);
