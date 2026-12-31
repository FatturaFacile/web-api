// <copyright file="DeleteReplyTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Removes a reply template of the company.</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteReplyTemplateCommand(Guid Id) : ICommand<Unit>;
