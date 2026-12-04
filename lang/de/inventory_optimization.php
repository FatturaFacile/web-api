<?php

declare(strict_types=1);

return [
    'messages' => [
        'ok' => 'Vorgang erfolgreich',
        'policy_saved' => 'Die Optimierungsrichtlinie wurde gespeichert.',
        'recalculated' => 'Die Bestandsoptimierung wurde neu berechnet.',
        'transfer_approved' => 'Die Umlagerung wurde genehmigt und der Umlagerungsauftrag wurde erstellt.',
        'transfer_rejected' => 'Der Umlagerungsvorschlag wurde abgelehnt: Die Menge bleibt im Bestellvorschlag.',
        'transfers_bulk_approved' => 'Die ausgewählten Umlagerungsvorschläge wurden verarbeitet.',
        'simulated' => 'Die Simulation wurde berechnet. Die Richtlinie wurde nicht geändert.',
        'simulation_applied' => 'Die simulierten Servicegrade wurden in die Richtlinie übernommen.',
    ],
    'errors' => [
        'transfer_not_pending' => 'Nur ein ausstehender Umlagerungsvorschlag kann entschieden werden (er ist :status).',
        'source_stock_insufficient' => 'Das Quelllager hat die Ware nicht mehr: :available verfügbar, :requested angefordert.',
        'warehouse_unknown' => 'Das Quell- oder Ziellager des Vorschlags existiert nicht mehr.',
        'transfer_suggestion_unknown' => 'Der Umlagerungsvorschlag existiert nicht.',
        'transfer_order_refused' => 'Für diesen Vorschlag konnte kein Umlagerungsauftrag erstellt werden.',
        'abc_shares_invalid' => 'Die Anteile A, B und C müssen zusammen 100 % ergeben.',
    ],
];
