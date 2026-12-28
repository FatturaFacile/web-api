// <copyright file="RecordHiveInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records an inspection of one hive.
/// </summary>
/// <param name="HiveId">The hive.</param>
/// <param name="Input">The observations.</param>
public sealed record RecordHiveInspectionCommand(Guid HiveId, InspectionInput Input) : ICommand<HiveInspectionDto>;
