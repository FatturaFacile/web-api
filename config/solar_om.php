<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Solar PV and BESS operations and maintenance (Mod 397)
|--------------------------------------------------------------------------
| Engineering constants and regulatory calendars. Thresholds and recurrences below are working assumptions taken from the
| public standards (IEC 61724-1, CEI EN 62446-3, CEI 0-16 / 0-21, ADM officina elettrica, OIBT) and must be confirmed by the
| O&M contractor before they are relied on in a contract.
*/
return [
    // Irradiance at standard test conditions (IEC 61724-1), kW/m2.
    'g_stc_kw_m2' => 1.0,
    // Cell temperature at standard test conditions, degrees Celsius.
    't_stc_c' => 25.0,
    // Default Pmax temperature coefficient (percent per degree Celsius) when a module does not carry its own.
    'default_gamma_pct_per_c' => -0.35,
    // Only hours above this plane-of-array irradiance count for the contractual availability (W/m2). A plant can override it.
    'default_irradiance_threshold_wm2' => 50,
    // Sibling strings of one MPPT deviating more than this (percent below the median) are flagged.
    'string_deviation_threshold_pct' => 10.0,
    // Days on which the pre / post washing performance ratio is averaged.
    'washing_window_days' => 7,
    // Minimum plane-of-array irradiation (kWh/m2/day) for a day to be comparable in the soiling and washing analyses.
    'min_comparable_irradiation' => 3.0,
    // Horizon over which the recovered energy of a washing is projected (days).
    'washing_projection_days' => 30,
    // Demineralised water: the reverse osmosis rinse must stay below this conductivity (microsiemens per centimetre).
    'max_water_conductivity_us_cm' => 50.0,
    // Soiling window analysed since the last washing (days).
    'soiling_window_days' => 60,
    // Obligations due within this many days are reported as expiring soon.
    'expiring_soon_days' => 60,

    // IEC class of a thermal anomaly by temperature difference to the neighbouring cells (kelvin).
    'thermography' => [
        'class_2_min_delta_t' => 10.0,
        'class_3_min_delta_t' => 20.0,
        // Linear degradation guaranteed by the manufacturer, percent of the nameplate Pmax per year (assumption: 0.55).
        'linear_degradation_pct_per_year' => 0.55,
        // Guaranteed Pmax at the end of the warranty, percent of the nameplate (assumption: 87.4 over 25 years).
        'end_of_warranty_pmax_pct' => 87.4,
    ],

    // Regulatory calendars. `years` recurs from the last completion (or the commissioning); `annual` is a fixed day of the year.
    'compliance' => [
        'spi_relay_test_5years_cei016_021' => ['country' => 'IT', 'every_years' => 5],
        'annual_customs_declaration_adm' => ['country' => 'IT', 'annual' => '03-31', 'needs_officina_elettrica' => true],
        'customs_license_fee_adm' => ['country' => 'IT', 'annual' => '12-16', 'needs_officina_elettrica' => true],
        'customs_fiscal_meter_calibration_3years_adm' => ['country' => 'IT', 'every_years' => 3, 'needs_officina_elettrica' => true],
        'gse_fuel_mix_and_incentive_compliance' => ['country' => 'IT', 'annual' => '06-30'],
        'ch_oibt_esti_periodic_inspection' => ['country' => 'CH', 'every_years' => 5],
        'ch_pronovo_ric_ru_compliance' => ['country' => 'CH', 'annual' => '12-31'],
    ],
    // Plants above this DC power need the ADM officina elettrica registrations (kWp).
    'adm_officina_elettrica_min_kwp' => 20.0,

    // Swiss QR-bill and the Italian FatturaPA are produced by the invoicing module from the jurisdiction of the plant.
    'billing' => [
        'it_vat_rate' => 22.0,
        'ch_vat_rate' => 8.1,
    ],
];
