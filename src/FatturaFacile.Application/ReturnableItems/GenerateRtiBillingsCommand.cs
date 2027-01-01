// <copyright file="GenerateRtiBillingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Creates the draft billings of a period.</summary>
/// <param name="Input">The input.</param>
public sealed record GenerateRtiBillingsCommand(RtiBillingRunInput Input) : ICommand<IReadOnlyList<RtiBillingDto>>, ITransactionalRequest;
