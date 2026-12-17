// <copyright file="WbsCpmDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>The critical path of the WBS.</summary>
/// <param name="ProjectFinish">The finish.</param>
/// <param name="CriticalPath">The critical leaves.</param>
/// <param name="CriticalNodeCount">Their number.</param>
public sealed record WbsCpmDto(DateOnly? ProjectFinish, IReadOnlyList<Guid> CriticalPath, int CriticalNodeCount);
