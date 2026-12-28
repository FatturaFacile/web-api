// <copyright file="OmniInboxBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>What applying the events of one callback did.</summary>
/// <param name="Processed">The number of events that changed something.</param>
/// <param name="Duplicate">Whether the body had been received before.</param>
/// <param name="FollowUps">The work to run afterwards.</param>
public sealed record OmniInboxBatch(int Processed, bool Duplicate, IReadOnlyList<OmniFollowUp> FollowUps);
