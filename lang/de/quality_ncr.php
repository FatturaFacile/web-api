<?php

declare(strict_types=1);

return [
    'follow_up_title' => 'Folgemassnahme: :title',
    'errors' => [
        'transition_not_allowed' => 'Von :from kann nicht zu :to gewechselt werden.',
        'containment_missing' => 'Geben Sie die Art oder die Sofortmassnahme an, bevor Sie sie abschliessen.',
        'actions_not_implemented' => 'Die Massnahmen müssen vor der Verifizierung abgeschlossen sein: :numbers.',
        'verification_date_required' => 'Geben Sie das Datum oder die Verzögerung der Wirksamkeitsprüfung an.',
        'analysis_other_nonconformity' => 'Die Analyse gehört nicht zu dieser Abweichung.',
        'root_cause_required' => 'Geben Sie die Grundursache an, um die Analyse abzuschliessen.',
        'analysis_in_use' => 'Die Analyse wird von einer CAPA-Massnahme referenziert und kann nicht gelöscht werden.',
        'upload_failed' => 'Die Datei konnte nicht gespeichert werden.',
        'ishikawa_category' => 'Zulässige Kategorien: man, machine, method, material, measurement, environment.',
    ],
    'report' => [
        'number' => 'Nummer', 'source' => 'Herkunft', 'severity' => 'Schweregrad', 'priority' => 'Priorität', 'status' => 'Status',
        'detected_at' => 'Festgestellt am', 'due_date' => 'Fälligkeit', 'department' => 'Abteilung', 'lot_number' => 'Charge',
        'affected_quantity' => 'Betroffene Menge', 'non_quality_cost' => 'Fehlerkosten',
        'containment' => 'Eindämmung', 'containment_type' => 'Art der Eindämmung', 'blocked_quantity' => 'Gesperrte Menge',
        'containment_action' => 'Sofortmassnahme', 'containment_completed_at' => 'Eindämmung abgeschlossen', 'root_cause' => 'Grundursache',
        'analyses' => 'Ursachenanalysen', 'none' => 'Keine', 'actions' => 'Korrektur- und Vorbeugemassnahmen', 'type' => 'Typ',
        'title' => 'Titel', 'due' => 'Fällig', 'check_due' => 'Prüfung bis', 'result' => 'Ergebnis', 'evidence' => 'Nachweise', 'timeline' => 'Verlauf',
    ],
    'enums' => [
        'source' => ['supplier' => 'Lieferant', 'customer_complaint' => 'Kundenreklamation', 'internal' => 'Intern', 'audit' => 'Audit', 'manufacturing' => 'Produktion'],
        'severity' => ['minor' => 'Gering', 'major' => 'Schwerwiegend', 'critical' => 'Kritisch'],
        'priority' => ['low' => 'Niedrig', 'medium' => 'Mittel', 'high' => 'Hoch', 'urgent' => 'Dringend'],
        'status' => ['open' => 'Offen', 'investigating' => 'In Untersuchung', 'containment' => 'Eindämmung', 'rca_in_progress' => 'Ursachenanalyse', 'capa_in_progress' => 'CAPA in Arbeit', 'verification' => 'Verifizierung', 'closed' => 'Geschlossen', 'cancelled' => 'Storniert'],
        'containment' => ['quarantine' => 'Quarantäne', 'rework' => 'Nacharbeit', 'scrap' => 'Ausschuss', 'sort' => 'Sortierung', 'return_to_vendor' => 'Rücksendung an Lieferant', 'use_as_is' => 'Verwendung mit Sonderfreigabe'],
        'method' => ['five_whys' => '5 Warum', 'ishikawa' => 'Ishikawa', 'eight_d' => '8D'],
        'category' => ['man' => 'Mensch', 'machine' => 'Maschine', 'method' => 'Methode', 'material' => 'Material', 'measurement' => 'Messung', 'environment' => 'Umwelt'],
        'capa_type' => ['corrective' => 'Korrektiv', 'preventive' => 'Präventiv'],
        'capa_status' => ['open' => 'Geplant', 'in_progress' => 'In Arbeit', 'completed' => 'Umgesetzt', 'verified' => 'Als wirksam verifiziert', 'ineffective' => 'Unwirksam', 'cancelled' => 'Storniert'],
        'event' => ['raised' => 'Erfasst', 'updated' => 'Geändert', 'status_changed' => 'Statuswechsel', 'closed' => 'Geschlossen', 'containment_completed' => 'Eindämmung abgeschlossen', 'evidence_added' => 'Nachweis hinzugefügt', 'evidence_removed' => 'Nachweis entfernt', 'rca_opened' => 'Analyse eröffnet', 'rca_updated' => 'Analyse geändert', 'rca_concluded' => 'Analyse abgeschlossen', 'rca_deleted' => 'Analyse gelöscht', 'capa_raised' => 'CAPA erfasst', 'verification_scheduled' => 'Verifizierung geplant'],
    ],
];
