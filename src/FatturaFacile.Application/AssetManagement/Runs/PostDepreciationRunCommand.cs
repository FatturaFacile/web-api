// <copyright file="PostDepreciationRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Posts the unposted charges of a statutory depreciation run to the general ledger.</summary>
/// <param name="Id">The run.</param>
public sealed record PostDepreciationRunCommand(Guid Id) : ICommand<DepreciationRunDto>, ITransactionalRequest;
