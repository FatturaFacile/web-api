// <copyright file="DeleteCrmMdfFundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Deletes a fund without approved or paid claims.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmMdfFundCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
