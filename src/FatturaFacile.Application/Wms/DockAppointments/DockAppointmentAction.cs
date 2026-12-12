// <copyright file="DockAppointmentAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The steps in the life of a dock appointment.
/// </summary>
public enum DockAppointmentAction
{
    /// <summary>The carrier arrived.</summary>
    CheckIn = 0,

    /// <summary>The carrier is done.</summary>
    Complete = 1,

    /// <summary>The booking is cancelled.</summary>
    Cancel = 2,

    /// <summary>The carrier never came.</summary>
    NoShow = 3,
}
