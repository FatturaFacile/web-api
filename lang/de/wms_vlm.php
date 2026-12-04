<?php

declare(strict_types=1);

return [
    'errors' => [
        'device_inactive' => 'Der Vertikallift ist deaktiviert: Es können keine Aufträge gesendet werden.',
        'device_in_use' => 'Der Vertikallift hat noch offene Aufträge: Warten Sie darauf oder brechen Sie sie zuerst ab.',
        'zone_other_warehouse' => 'Die Zone gehört nicht zum Lager des Vertikallifts.',
        'gateway_silent' => 'Das Gateway des Vertikallifts hat nicht geantwortet.',
        'gateway_failed' => 'Der Vertikallift hat einen Fehler gemeldet.',
        'not_retryable' => 'Ein Auftrag mit Status :status kann nicht erneut gesendet werden: nur ein fehlgeschlagener.',
        'already_closed' => 'Der Auftrag hat bereits den Status :status.',
        'cancel_refused' => 'Das Gateway des Vertikallifts hat die Rücknahme des Auftrags abgelehnt.',
    ],
];
