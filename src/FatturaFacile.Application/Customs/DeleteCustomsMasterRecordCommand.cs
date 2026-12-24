// <copyright file="DeleteCustomsMasterRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Deletes a code of the company.</summary>
/// <param name="DataType">The code table of the URL.</param>
/// <param name="Id">The row.</param>
public sealed record DeleteCustomsMasterRecordCommand(string DataType, Guid Id) : ICommand<Unit>, ITransactionalRequest;
