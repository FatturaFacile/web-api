// <copyright file="CreateYearEndRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Stores the year-end adjustment of an agreement as a simulated run.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Input">The input.</param>
public sealed record CreateYearEndRunCommand(Guid AgreementId, YearEndInput Input) : ICommand<RunDetailDto>, ITransactionalRequest;
