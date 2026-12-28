// <copyright file="NeverStoreRequestAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Idempotency;

/// <summary>
/// Marks an action whose request must leave no trace in the idempotency store even with an "Idempotency-Key": the
/// record would tie the caller and the time to a fingerprint of the body, which for a secret ballot reveals the choice.
/// The action has to refuse duplicates by itself.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class NeverStoreRequestAttribute : Attribute;
