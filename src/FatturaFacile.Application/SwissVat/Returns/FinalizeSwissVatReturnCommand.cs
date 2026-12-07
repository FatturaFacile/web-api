// <copyright file="FinalizeSwissVatReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Finalizes a Swiss VAT return, which freezes it ("POST /api/v1/swiss-vat/returns/{id}/finalize").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record FinalizeSwissVatReturnCommand(Guid Id) : ICommand<SwissVatDeclarationDto>, ITransactionalRequest;
