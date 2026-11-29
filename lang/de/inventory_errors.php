<?php

declare(strict_types=1);

return [
    'adjustment' => [
        'approve_only_pending' => 'Die Korrektur hat den Status :status: Nur eine ausstehende Korrektur kann genehmigt werden.',
        'reject_only_pending' => 'Die Korrektur hat den Status :status: Nur eine ausstehende Korrektur kann abgelehnt werden.',
        'managed_by_count_approvals' => 'Diese Korrektur enthält die Differenzen einer Inventur und wird über die Genehmigungsstufen dieser Inventur entschieden.',
    ],
    'lot_restricted_status' => 'Die Charge :lot befindet sich im Status [:status] und darf nicht entnommen, umgelagert, verbraucht oder versendet werden.',
    'lot_expired' => 'Die Charge :lot ist abgelaufen und darf nicht entnommen, umgelagert, verbraucht oder versendet werden.',
    'serial_restricted_status' => 'Die Seriennummer :serial befindet sich im Status [:status] und darf nicht entnommen, umgelagert, verbraucht oder versendet werden.',
    'lot_tracking_required' => 'Für den chargengeführten Artikel :sku ist eine Chargennummer erforderlich.',
    'serial_tracking_required' => 'Für den seriennummerngeführten Artikel :sku ist eine Seriennummer erforderlich.',
    'lot_cycle_detected' => 'Eine Charge kann weder direkt noch indirekt Bestandteil ihrer selbst sein.',
];
