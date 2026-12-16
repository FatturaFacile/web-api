// <copyright file="CreatePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Creates a dunning policy with its levels.</summary>
public sealed record CreatePolicyCommand : PolicyFields, ICommand<PolicyDto>, ITransactionalRequest;
