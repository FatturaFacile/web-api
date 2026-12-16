// <copyright file="DisposeAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Disposes of an asset or of a share of it: sale, scrapping, retirement, donation or loss.</summary>
public sealed record DisposeAssetCommand : DisposalFields, ICommand<AssetDisposalDto>, ITransactionalRequest;
