// <copyright file="DeleteRecipientCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Deletes a declaration.</summary>
/// <param name="Id">The declaration.</param>
public sealed record DeleteRecipientCertificateCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
