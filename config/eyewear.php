<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Eyewear manufacturing, subcontracting, sample bags and UDI (Mod 378)
|--------------------------------------------------------------------------
| Working assumptions of the vertical, to be reviewed with the quality manager and the regulatory affairs officer of each company:
| the physiological scrap of every subcontracted stage, the laser marking templates, the GS1 company prefix of the barcodes, the
| trade fairs and the lens filter categories of the sunglasses (EN ISO 12312-1).
*/
return [
    // GS1 company prefix (7 to 9 digits) of the EAN-13 / GTIN barcodes; the item reference fills the remaining digits.
    'gs1_company_prefix' => env('EYEWEAR_GS1_COMPANY_PREFIX', '8051234'),

    // Hang tag ("coda di topo") barcodes are a Code 128 string made of this prefix and the zero padded sequence of the variant.
    'hangtag_prefix' => 'HT',

    // A variant is ready to ship while at least this many frames are on hand.
    'ready_to_ship_threshold' => 1,

    // Laser marking templates (inner temples). Placeholders: {brand} {model} {color} {color_code} {caliber} {origin} {lens} {filter} {ce}.
    'laser_template_left' => '{brand} | {model} | {color} | {caliber} | {ce} | UKCA | {origin}',
    'laser_template_right' => '{brand} | {model} | {color_code}',

    // Physiological scrap (percent of the pieces entering the stage) expected from every stage of the subcontracting chain, and the
    // variance (percentage points) above which a stage is flagged.
    'stage_scrap_percent' => [
        'CNC_MILLING' => 6.0,
        'TUMBLING' => 1.5,
        'CORE_WIRE_INSERTION' => 2.0,
        'SOLDERING' => 3.0,
        'PLATING_COLORING' => 4.0,
        'LENS_EDGING_ASSEMBLY' => 2.5,
        'LASER_MARKING_QC' => 1.0,
    ],
    'scrap_variance_alert_points' => 1.5,

    // Duration in days of every stage, used to forecast the lot ETA (tumbling takes 72 hours).
    'stage_days' => [
        'CNC_MILLING' => 4,
        'TUMBLING' => 3,
        'CORE_WIRE_INSERTION' => 2,
        'SOLDERING' => 2,
        'PLATING_COLORING' => 7,
        'LENS_EDGING_ASSEMBLY' => 3,
        'LASER_MARKING_QC' => 1,
    ],

    // Company seeded by the demo seeder (EyewearDemoSeeder); the first company when empty.
    'demo_tenant' => env('EYEWEAR_DEMO_TENANT'),

    // Trade fairs and campaigns that sample bags and orders refer to.
    'campaigns' => ['MIDO', 'SILMO', 'OPTI', 'DATE', 'SEASON'],

    // Countries of origin printed on the temple and the declarations.
    'origins' => ['MADE_IN_ITALY', 'SWISS_MADE', 'MADE_IN_EU', 'OTHER'],

    // Standards by regulatory classification.
    'standards' => [
        'MEDICAL_DEVICE_CLASS_I_MDR' => 'ISO 12870',
        'PPE_SUNGLASSES_ISO12312' => 'ISO 12312-1',
    ],

    // Visible light transmission range (percent) of the sunglass filter categories, EN ISO 12312-1.
    'filter_categories' => [
        0 => ['min' => 80.0, 'max' => 100.0],
        1 => ['min' => 43.0, 'max' => 80.0],
        2 => ['min' => 18.0, 'max' => 43.0],
        3 => ['min' => 8.0, 'max' => 18.0],
        4 => ['min' => 3.0, 'max' => 8.0],
    ],

    // Locales of the multilingual leaflet of the sunglasses.
    'leaflet_locales' => ['it', 'en', 'de', 'fr'],

    // VAT rate applied to the invoice of the frames not returned from a sample bag (Italy; Switzerland uses 8.1).
    'missing_invoice_vat' => ['IT' => 22.0, 'CH' => 8.1],
];
