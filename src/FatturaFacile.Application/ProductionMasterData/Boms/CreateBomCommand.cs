// <copyright file="CreateBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Creates a draft revision.</summary>
public sealed record CreateBomCommand : BomFields, ICommand<BomDto>, ITransactionalRequest;
