// <copyright file="ValidateCustomsDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Checks a declaration against the code tables and the e-dec schema.</summary>
/// <param name="Id">The declaration.</param>
public sealed record ValidateCustomsDeclarationCommand(Guid Id) : ICommand<CustomsValidationResultDto>, ITransactionalRequest;
