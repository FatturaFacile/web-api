// <copyright file="DeleteItalianVatEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Deletes a line that is not printed ("DELETE /api/v1/italian-vat/register-entries/{id}").
/// </summary>
/// <param name="Id">The line.</param>
public sealed record DeleteItalianVatEntryCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
