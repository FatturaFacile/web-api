// <copyright file="ConvertTenderToContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// Converts an awarded tender into a framework agreement with its CIG and CUP codes ("POST /api/v1/sales-bounded-context/tenders/{id}/convert-contract").
/// </summary>
/// <param name="Id">The tender.</param>
public sealed record ConvertTenderToContractCommand(Guid Id) : ICommand<SbcPublicPrivateTenderDto>, ITransactionalRequest;
