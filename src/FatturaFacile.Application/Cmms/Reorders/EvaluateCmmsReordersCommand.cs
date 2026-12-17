// <copyright file="EvaluateCmmsReordersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Checks the stock of every spare part and raises the missing reorder requests.</summary>
public sealed record EvaluateCmmsReordersCommand : ICommand<CmmsReorderEvaluationDto>, ITransactionalRequest;
