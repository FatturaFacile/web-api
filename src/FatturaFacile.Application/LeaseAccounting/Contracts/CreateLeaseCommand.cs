// <copyright file="CreateLeaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Drafts a lease.</summary>
public sealed record CreateLeaseCommand : LeaseContractFields, ICommand<LeaseContractDto>, ITransactionalRequest;
