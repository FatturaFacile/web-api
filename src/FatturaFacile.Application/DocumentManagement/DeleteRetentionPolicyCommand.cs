// <copyright file="DeleteRetentionPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Deletes a retention policy (owners and administrators); the documents that followed it follow none.</summary>
/// <param name="Id">The policy.</param>
public sealed record DeleteRetentionPolicyCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
