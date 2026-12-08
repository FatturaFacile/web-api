// <copyright file="ResubmitAndSendFpaDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Sends the corrected invoice of a rejected envelope again. Not transactional as a whole: the outcome of the channel
/// must be kept even when it is a failure.
/// </summary>
/// <param name="Id">The rejected envelope.</param>
public sealed record ResubmitAndSendFpaDocumentCommand(Guid Id) : ICommand<FpaDocumentDto>;
