// <copyright file="CreateCmmsPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Creates a maintenance plan.</summary>
public sealed record CreateCmmsPlanCommand : CmmsPlanFields, ICommand<CmmsPlanDto>, ITransactionalRequest;
