<?php

declare(strict_types=1);

return [
    'messages' => [
        'lookup_done' => 'Registersuche abgeschlossen.',
        'duplicates_checked' => 'Duplikatprüfung abgeschlossen.',
        'preview_loaded' => 'Zusammenführungsvorschau geladen.',
        'merged' => 'Die Stammdaten wurden zusammengeführt.',
        'listed' => 'Liste erfolgreich abgerufen.',
        'candidate_resolved' => 'Die Entscheidung wurde erfasst.',
        'batch_queued' => 'Die Anreicherung und der Duplikatscan wurden eingereiht.',
    ],
    'errors' => [
        'title' => 'Stammdatenregel verletzt',
        'detect_needs_a_key' => 'Geben Sie mindestens einen Namen, eine MWST-Nummer, einen Steuercode, eine IBAN, eine E-Mail oder eine Telefonnummer ein.',
        'partner_not_found' => 'Einer der Partner existiert nicht, gehört zu einer anderen Firma oder wurde bereits zusammengeführt.',
        'candidate_not_found' => 'Duplikatkandidat nicht gefunden.',
        'candidate_already_resolved' => 'Dieser Kandidat wurde bereits entschieden.',
        'candidate_not_mergeable' => 'Dieser Kandidat hat keinen zweiten gespeicherten Partner und kann nicht zusammengeführt werden.',
        'resolution_action_invalid' => 'Wählen Sie Merge, KeepBoth oder Discard.',
        'merge_nothing_to_absorb' => 'Wählen Sie mindestens einen Partner, der in den führenden Datensatz übernommen wird.',
        'merge_into_itself' => 'Ein Partner kann nicht mit sich selbst zusammengeführt werden.',
        'merge_survivor_not_in_candidate' => 'Der führende Datensatz muss einer der beiden Partner des Kandidaten sein.',
        'merge_field_not_mergeable' => 'Das Feld :field kann bei einer Zusammenführung nicht gewählt werden.',
        'merge_resolution_source_invalid' => 'Der Wert des Feldes :field muss von einem der zusammengeführten Partner stammen.',
        'merge_reference_blocked' => 'Die Partner können nicht zusammengeführt werden: Ein Verweis kann nicht verschoben werden (:detail).',
    ],
];
