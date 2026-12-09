// <copyright file="ParkConfigLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// The operating parameters of the park.
/// </summary>
/// <param name="BufferMinutes">The minutes the harnesses are held before and after a slot.</param>
/// <param name="TeacherFreeRatio">The students per free teacher.</param>
/// <param name="TeacherFreePerDisabled">The free teachers per disabled student.</param>
/// <param name="PicnicCapacity">The seats of the picnic area.</param>
public sealed record ParkConfigLookupDto(int BufferMinutes, int TeacherFreeRatio, int TeacherFreePerDisabled, int PicnicCapacity);
