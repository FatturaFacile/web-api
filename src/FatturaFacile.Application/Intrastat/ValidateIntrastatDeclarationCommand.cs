// <copyright file="ValidateIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Checks a declaration that was not submitted and marks it as validated when it is complete.</summary>
/// <param name="Id">The declaration.</param>
public sealed record ValidateIntrastatDeclarationCommand(Guid Id) : ICommand<IntrastatDeclarationDto>, ITransactionalRequest;
