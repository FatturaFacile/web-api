// <copyright file="StartAcademyMissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Starts a mission for the caller; starting it again returns the existing progress.
/// </summary>
/// <param name="MissionId">The mission.</param>
/// <param name="Locale">The requested locale.</param>
public sealed record StartAcademyMissionCommand(Guid MissionId, string? Locale) : ICommand<MissionProgressDto>, ITransactionalRequest, IAcademyLocaleRequest;
