// <copyright file="RevokeAllTrustedDevicesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Revokes every trusted device of the signed-in user; the answer is the number of devices revoked.
/// </summary>
public sealed record RevokeAllTrustedDevicesCommand : ICommand<int>, ITransactionalRequest;
