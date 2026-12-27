// <copyright file="CampaignInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A campaign sent by a client; an update changes only the members it sends.</summary>
public sealed class CampaignInput
{
    /// <summary>Gets the name.</summary>
    public string? Name
    {
        get;
        init
        {
            field = value;
            HasName = true;
        }
    }

    /// <summary>Gets the channel.</summary>
    public string? Channel
    {
        get;
        init
        {
            field = value;
            HasChannel = true;
        }
    }

    /// <summary>Gets the purpose.</summary>
    public string? Purpose
    {
        get;
        init
        {
            field = value;
            HasPurpose = true;
        }
    }

    /// <summary>Gets the segment.</summary>
    public Guid? SegmentId
    {
        get;
        init
        {
            field = value;
            HasSegmentId = true;
        }
    }

    /// <summary>Gets the subject.</summary>
    public string? Subject
    {
        get;
        init
        {
            field = value;
            HasSubject = true;
        }
    }

    /// <summary>Gets the text.</summary>
    public string? Body
    {
        get;
        init
        {
            field = value;
            HasBody = true;
        }
    }

    /// <summary>Gets a value indicating whether the name was sent.</summary>
    internal bool HasName { get; private set; }

    /// <summary>Gets a value indicating whether the channel was sent.</summary>
    internal bool HasChannel { get; private set; }

    /// <summary>Gets a value indicating whether the purpose was sent.</summary>
    internal bool HasPurpose { get; private set; }

    /// <summary>Gets a value indicating whether the segment was sent.</summary>
    internal bool HasSegmentId { get; private set; }

    /// <summary>Gets a value indicating whether the subject was sent.</summary>
    internal bool HasSubject { get; private set; }

    /// <summary>Gets a value indicating whether the text was sent.</summary>
    internal bool HasBody { get; private set; }
}
