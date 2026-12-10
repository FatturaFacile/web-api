// <copyright file="CreateClmObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Adds an obligation to a contract. The obligation starts pending; its owner defaults to the user who creates it.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record CreateClmObligationCommand(Guid Id) : ClmObligationFields, ICommand<ClmObligationDto>, ITransactionalRequest;
