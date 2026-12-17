// <copyright file="EvaluateCmmsPlansCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Generates the work orders of the plans that are due.</summary>
public sealed record EvaluateCmmsPlansCommand : ICommand<CmmsPlanEvaluationDto>, ITransactionalRequest;
