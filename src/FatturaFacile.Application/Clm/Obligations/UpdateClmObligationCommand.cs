// <copyright file="UpdateClmObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Changes the sent fields of an obligation.
/// </summary>
/// <param name="Id">The obligation.</param>
public sealed record UpdateClmObligationCommand(Guid Id) : ClmObligationFields, ICommand<ClmObligationDto>, ITransactionalRequest;
