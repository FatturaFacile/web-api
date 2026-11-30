<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Outpatient surgery clinic vertical (Mod 309 / Issue #555)
|--------------------------------------------------------------------------
|
| Day-surgery centres, outpatient surgery clinics and private clinics (Switzerland and Italy). Every label of the vertical lives in the translation store
| (seeders SurgeryClinicVerticalDictionarySeeder, group SURGERY_CLINIC) and is served by GET /api/v1/verticals/surgery-clinic/dictionary.
| The tariff values, the sterility validity and the regulatory codes below are REFERENCE values taken as a starting point of the clinic: the clinic and its
| billing partner must check them against the current tariff structures (TARMED / TARDOC, SwissDRG, regional nomenclature) before relying on them.
*/

return [
    'scheduling' => [
        // Minutes of preparation (anaesthesia induction, positioning) before the surgery when the booking does not say.
        'default_prep_minutes' => 15,
        // Minutes in the recovery bed after the surgery when the booking does not say (0 means no bed).
        'default_recovery_minutes' => 60,
        // Minutes a used kit needs to go through the sterilisation department before another procedure can book it.
        'kit_turnaround_minutes' => 90,
    ],

    'sterility' => [
        // Days a sterilised kit stays sterile in its packaging (event related sterility is checked on top by the cycle result).
        'validity_days' => 180,
    ],

    'checklist' => [
        // The final counts must match the initial counts to the unit for the Sign-Out and the closure.
        'counts_must_match' => true,
    ],

    'narcotics' => [
        // A second member of the team witnesses every narcotic (BetmG / DPR 309/90 register).
        'witness_required' => true,
    ],

    'tariffs' => [
        // Value of one tax point in CHF by tariff system (reference values; the cantonal tariff contract decides).
        'tax_point_value' => ['tarmed' => 0.89, 'tardoc' => 0.87],
        // SwissDRG base rate (Baserate) in CHF per cost weight point (reference value).
        'swissdrg_base_rate' => 10500.00,
        'currency' => ['CH' => 'CHF', 'IT' => 'EUR'],
    ],

    'switzerland' => [
        'namespace' => 'http://www.forum-datenaustausch.ch/invoice',
        'language' => 'it',
    ],

    'italy' => [
        // Sistema Tessera Sanitaria: SR = health services, flag I = insertion.
        'sistema_ts' => ['expense_type' => 'SR', 'flag_operation' => 'I', 'vat_nature' => 'N4', 'vat_rate' => 0.0],
        'healthcare_vat_nature' => 'N4',
        'healthcare_legal_reference' => 'Art. 10, comma 1, n. 18, D.P.R. 633/72',
    ],

    'fees' => [
        // Statement number prefix of the doctor settlements.
        'statement_prefix' => 'FEE',
    ],
];
