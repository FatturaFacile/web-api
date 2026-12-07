// <copyright file="ValidateSwissVatXmlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Validates the eCH-0217 XML of a return ("POST /api/v1/swiss-vat/returns/{id}/validate").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record ValidateSwissVatXmlCommand(Guid Id) : ICommand<SuisseTaxValidationResultDto>, ITransactionalRequest;
