// <copyright file="RecordInspectionBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records the same observations on several hives of one apiary, all or nothing.
/// </summary>
/// <param name="ApiaryId">The apiary.</param>
/// <param name="HiveIds">The hives.</param>
/// <param name="Input">The observations.</param>
public sealed record RecordInspectionBatchCommand(Guid? ApiaryId, IReadOnlyList<Guid?>? HiveIds, InspectionInput Input)
    : ICommand<IReadOnlyList<HiveInspectionDto>>;
