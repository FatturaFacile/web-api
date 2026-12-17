// <copyright file="RecordConditionReadingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.Assets;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Records and evaluates a batch of readings, all or nothing.</summary>
/// <param name="Readings">The readings.</param>
public sealed record RecordConditionReadingsCommand(IReadOnlyList<ConditionReadingInput> Readings) : ICommand<IReadOnlyList<ConditionReadingDto>>, ITransactionalRequest;
