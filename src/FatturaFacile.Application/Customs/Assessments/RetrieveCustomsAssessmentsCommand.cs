// <copyright file="RetrieveCustomsAssessmentsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Downloads what the channel issued in a period.</summary>
/// <param name="DateFrom">The first day.</param>
/// <param name="DateTo">The last day.</param>
public sealed record RetrieveCustomsAssessmentsCommand(Optional<DateOnly?> DateFrom, Optional<DateOnly?> DateTo) : ICommand<CustomsRetrievalRunDto>;
