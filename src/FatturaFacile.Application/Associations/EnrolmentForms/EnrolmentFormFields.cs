// <copyright file="EnrolmentFormFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Enrolment;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>The writable values of an enrolment form; a value that is not sent is kept on update.</summary>
public sealed class EnrolmentFormFields
{
    private readonly List<string> _provided = [];

    /// <summary>Gets or sets the title.</summary>
    public string? Title
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Title));
        }
    }

    /// <summary>Gets or sets the description.</summary>
    public string? Description
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Description));
        }
    }

    /// <summary>Gets or sets the associative year.</summary>
    public Guid? YearId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(YearId));
        }
    }

    /// <summary>Gets or sets the membership type.</summary>
    public Guid? MembershipTypeId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(MembershipTypeId));
        }
    }

    /// <summary>Gets or sets the approval mode.</summary>
    public string? ApprovalMode
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(ApprovalMode));
        }
    }

    /// <summary>Gets or sets whether the form is active.</summary>
    public bool? IsActive
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(IsActive));
        }
    }

    /// <summary>Gets or sets when the form opens.</summary>
    public DateTime? OpensAt
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(OpensAt));
        }
    }

    /// <summary>Gets or sets when the form closes.</summary>
    public DateTime? ClosesAt
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(ClosesAt));
        }
    }

    /// <summary>Gets or sets the extra fields.</summary>
    public IReadOnlyList<EnrolmentFieldDefinition>? Fields
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Fields));
        }
    }

    /// <summary>Tells whether a value was sent.</summary>
    /// <param name="property">The property name.</param>
    /// <returns><see langword="true"/> when it was sent.</returns>
    public bool Has(string property) => _provided.Contains(property);
}
