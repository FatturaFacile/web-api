<?php

declare(strict_types=1);

return [
    'messages' => [
        'bundle' => 'Übersetzungs-Bundle geladen.',
        'entries' => 'Wörterbucheinträge geladen.',
        'saved' => 'Übersetzungen gespeichert.',
        'reset' => 'Übersetzungen auf den Systemstandard zurückgesetzt.',
        'import_preview' => 'Importvorschau: Es wurde nichts gespeichert.',
        'import_committed' => 'Übersetzungen importiert.',
        'presets' => 'Terminologie-Presets geladen.',
        'preset_preview' => 'Preset-Vorschau geladen.',
        'preset_applied' => 'Terminologie-Preset angewendet.',
        'preset_rolled_back' => 'Terminologie-Preset zurückgenommen.',
    ],
    'validation' => [
        'reset_scope' => 'Wählen Sie die Schlüssel, einen Modulbereich oder alle Anpassungen zum Zurücksetzen.',
    ],
    'errors' => [
        'unknown_locale_title' => 'Unbekannte Sprache',
        'unknown_locale' => 'Die Sprache :locale wird nicht unterstützt. Verwenden Sie it-CH, it-IT, de-CH, fr-CH oder en-US.',
        'metadata_forbidden_title' => 'Metadaten nicht verfügbar',
        'metadata_forbidden' => 'Nur die Administratoren des Unternehmens können die Übersetzungs-Metadaten lesen.',
        'invalid_override_title' => 'Ungültige Übersetzung',
        'unsupported_locale' => 'Die Sprache :locale kann nicht angepasst werden.',
        'import_invalid_title' => 'Ungültige Importdatei',
        'import_unreadable' => 'Die hochgeladene Datei konnte nicht gelesen werden.',
        'import_invalid' => 'Die Datei kann nicht importiert werden (:reason).',
        'fiscal_protected_title' => 'Gesetzlicher Text',
        'fiscal_protected' => 'Ein gesetzlicher Text offizieller Dokumente kann nicht angepasst werden.',
        'fiscal_acknowledgement_required' => 'Der Text :key ist eine steuerliche Bezeichnung: Bestätigen Sie den Steuerhinweis, um ihn anzupassen.',
        'rejected_title' => 'Übersetzungen abgelehnt',
        'rejected' => ':count Übersetzung(en) wurden abgelehnt, es wurde nichts gespeichert.',
        'preset_not_found_title' => 'Preset nicht gefunden',
    ],
];
