// <copyright file="ParkSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// The operating parameters of the park of the active company.
/// </summary>
/// <param name="BufferMinutes">The minutes the harnesses are held before and after a slot.</param>
/// <param name="TeacherFreeRatio">The students per free teacher.</param>
/// <param name="TeacherFreePerDisabled">The free teachers per disabled student.</param>
/// <param name="PicnicCapacity">The seats of the picnic area.</param>
/// <param name="WaiverVersionId">The version of the legal text of the waiver.</param>
/// <param name="WristbandPalette">The wristband colours.</param>
public sealed record ParkSettings(
    int BufferMinutes,
    int TeacherFreeRatio,
    int TeacherFreePerDisabled,
    int PicnicCapacity,
    string WaiverVersionId,
    IReadOnlyList<string> WristbandPalette);
