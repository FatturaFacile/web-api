// <copyright file="FileTaxVstRefundClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Files a refund claim; refused once it has expired.</summary>
/// <param name="Id">The claim.</param>
public sealed record FileTaxVstRefundClaimCommand(Guid Id) : ICommand<TaxVstRefundClaimDto>, ITransactionalRequest;
