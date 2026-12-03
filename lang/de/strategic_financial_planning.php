<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'simulated' => 'Das Szenario wurde neu berechnet.',
        'results_saved' => 'Das Szenario und seine Ergebnisse wurden gespeichert.',
        'plan_created' => 'Der Plan wurde mit den voreingestellten Szenarien erstellt.',
        'plan_saved' => 'Der Plan wurde gespeichert.',
        'plan_deleted' => 'Der Plan wurde gelöscht.',
        'opening_saved' => 'Die Eröffnungsbilanz wurde gespeichert.',
        'scenario_saved' => 'Das Szenario wurde gespeichert.',
        'scenario_deleted' => 'Das Szenario wurde gelöscht.',
    ],
    'errors' => [
        'no_ledger_history' => 'Die Buchhaltung enthält keine Buchungen: Geben Sie die Eröffnungssalden manuell ein.',
        'opening_required' => 'Die Eröffnungssalden sind erforderlich.',
        'preset_not_deletable' => 'Die voreingestellten Szenarien können nicht gelöscht werden.',
        'range_order' => 'Der erste Monat der Abweichung darf nicht nach dem letzten liegen.',
        'write_required' => 'Zum Speichern eines Szenarios ist Schreibzugriff auf das Modul Finanzplanung nötig.',
        'unknown_driver' => 'Der Treiber ":driver" existiert nicht.',
        'driver_out_of_range' => 'Der Treiber ":driver" muss zwischen :min und :max liegen.',
    ],
];
