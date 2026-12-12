// <copyright file="ExpireSddMandatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Expires the mandates that ended or were not used for 36 months.</summary>
public sealed record ExpireSddMandatesCommand : ICommand<SddExpiryDto>, ITransactionalRequest;
