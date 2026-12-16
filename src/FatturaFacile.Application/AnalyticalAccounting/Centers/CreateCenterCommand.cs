// <copyright file="CreateCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Creates a cost or profit center.</summary>
public sealed record CreateCenterCommand : CenterFields, ICommand<CenterDto>, ITransactionalRequest;
