// <copyright file="ReclassifyRunLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Changes the treatment of one cost of an editable run.</summary>
/// <param name="Id">The run.</param>
/// <param name="Change">The reclassification.</param>
public sealed record ReclassifyRunLineCommand(Guid Id, RunOverrideInput Change) : ICommand<RunDetailDto>, ITransactionalRequest;
