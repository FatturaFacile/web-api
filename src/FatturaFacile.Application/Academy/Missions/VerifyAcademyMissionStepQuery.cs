// <copyright file="VerifyAcademyMissionStepQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Reports whether a started mission has been completed. Completion is decided only by ERP events evaluated on the server,
/// so nothing the client sends changes it.
/// </summary>
/// <param name="MissionId">The mission.</param>
/// <param name="Locale">The requested locale.</param>
public sealed record VerifyAcademyMissionStepQuery(Guid MissionId, string? Locale) : IQuery<MissionProgressDto>, IAcademyLocaleRequest;
