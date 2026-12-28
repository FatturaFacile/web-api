// <copyright file="CourseFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>
/// The fields of a course in a create or update request. A property knows whether the request carried it, so that an
/// update changes only what was sent and an explicit null clears a value.
/// </summary>
public sealed class CourseFields
{
    private readonly List<string> _provided = [];

    /// <summary>Gets or sets the recurring, event or big_event.</summary>
    public string? Kind
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Kind));
        }
    }

    /// <summary>Gets or sets the code.</summary>
    public string? Code
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Code));
        }
    }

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

    /// <summary>Gets or sets the location.</summary>
    public string? Location
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Location));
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

    /// <summary>Gets or sets the discipline.</summary>
    public Guid? DisciplineId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(DisciplineId));
        }
    }

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(DepartmentId));
        }
    }

    /// <summary>Gets or sets the resource.</summary>
    public Guid? ResourceId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(ResourceId));
        }
    }

    /// <summary>Gets or sets the access area.</summary>
    public Guid? AccessAreaId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(AccessAreaId));
        }
    }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(CostCenterId));
        }
    }

    /// <summary>Gets or sets the fee plan.</summary>
    public Guid? FeePlanId
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(FeePlanId));
        }
    }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly? StartsOn
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(StartsOn));
        }
    }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndsOn
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(EndsOn));
        }
    }

    /// <summary>Gets or sets the places.</summary>
    public int? Capacity
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Capacity));
        }
    }

    /// <summary>Gets or sets the waiting list switch.</summary>
    public bool? WaitlistEnabled
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(WaitlistEnabled));
        }
    }

    /// <summary>Gets or sets the automatic closing switch.</summary>
    public bool? AutoCloseWhenFull
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(AutoCloseWhenFull));
        }
    }

    /// <summary>Gets or sets the open registrations switch.</summary>
    public bool? RegistrationsOpen
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(RegistrationsOpen));
        }
    }

    /// <summary>Gets or sets the medical certificate needed.</summary>
    public string? RequiredCertificate
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(RequiredCertificate));
        }
    }

    /// <summary>Gets or sets the status.</summary>
    public string? Status
    {
        get;
        set
        {
            field = value;
            _provided.Add(nameof(Status));
        }
    }

    /// <summary>Tells whether the request carried a property.</summary>
    /// <param name="property">The property name.</param>
    /// <returns><see langword="true"/> when it was sent.</returns>
    public bool Has(string property) => _provided.Contains(property);
}
