// <copyright file="DeleteSignatureTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Deletes a signature template; the envelopes made from it are not affected.</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteSignatureTemplateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
