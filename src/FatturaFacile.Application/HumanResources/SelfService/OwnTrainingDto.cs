// <copyright file="OwnTrainingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>The own training records and certifications.</summary>
/// <param name="TrainingRecords">The enrollments, newest assignment first.</param>
/// <param name="Certifications">The certifications, the first to expire first.</param>
public sealed record OwnTrainingDto(IReadOnlyList<OwnTrainingRecordDto> TrainingRecords, IReadOnlyList<OwnCertificationDto> Certifications);
