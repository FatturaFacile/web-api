<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'obligation_saved' => 'Die Erhebungspflicht wurde gespeichert.',
        'obligation_deleted' => 'Die Erhebungspflicht wurde gelöscht.',
        'calendar_seeded' => 'Der gesetzliche Kalender wurde erstellt.',
        'run_compiled' => 'Die Erhebung wurde erstellt und geprüft.',
        'field_overridden' => 'Der Wert wurde korrigiert und die Prüfungen wurden wiederholt.',
        'override_cleared' => 'Die Korrektur wurde entfernt und die Prüfungen wurden wiederholt.',
        'receipt_saved' => 'Die Übermittlungsbestätigung wurde erfasst.',
        'rule_saved' => 'Die Zuordnungsregel wurde gespeichert.',
        'rule_deleted' => 'Die Zuordnungsregel wurde gelöscht.',
    ],
    'errors' => [
        'obligation_not_found' => 'Erhebungspflicht nicht gefunden.',
        'run_not_found' => 'Meldung nicht gefunden.',
        'field_not_found' => 'Fragebogenfeld nicht gefunden.',
        'rule_not_found' => 'Zuordnungsregel nicht gefunden.',
        'obligation_frozen' => 'Die Erhebungspflicht wurde bereits übermittelt und kann nicht mehr geändert werden.',
        'wrong_authority' => 'Diese Erhebungspflicht gehört zu einer anderen Statistikbehörde (:authority).',
        'invalid_export_format' => 'Das Exportformat :format ist für diese Erhebung nicht verfügbar.',
        'survey_authority_mismatch' => 'Die Erhebung :survey gehört nicht zur gewählten Behörde.',
        'invalid_reference_period' => 'Die Referenzperiode :period passt nicht zur Periodizität der Erhebung.',
        'biennial_even_year_required' => 'Diese Erhebung findet nur in geraden Jahren statt (:year).',
        'duplicate_obligation' => 'Die Erhebungspflicht :survey für :period existiert bereits.',
        'override_reason_required' => 'Für eine manuelle Korrektur ist eine Begründung zwingend.',
        'export_blocked' => 'Die offizielle Datei kann nicht erzeugt werden, solange eine Plausibilitätsprüfung der Stufe FEHLER fehlschlägt.',
        'export_required' => 'Erzeuge die offizielle Datei, bevor du die Übermittlung erfasst.',
        'run_not_latest' => 'Nur die neueste Meldung kann übermittelt werden.',
        'rule_read_only' => 'Die Standard-Zuordnungsregeln des Systems sind schreibgeschützt: Lege für das Feld eine Firmenregel an.',
        'rule_exists' => 'Für das Feld :field existiert bereits eine Firmenregel.',
        'field_not_mappable' => 'Das Feld :field ist eine berechnete Summe und kann nicht zugeordnet werden.',
    ],
];
