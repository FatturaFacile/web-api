<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'policy_saved' => 'Die KI-Governance-Richtlinie wurde gespeichert.',
        'routing_saved' => 'Die Routing-Regel wurde gespeichert.',
        'routing_deleted' => 'Die Routing-Regel wurde entfernt.',
        'routing_tested' => 'Der Verbindungstest wurde abgeschlossen.',
        'budget_saved' => 'Das Budget wurde gespeichert.',
        'budget_deleted' => 'Das Budget wurde entfernt.',
        'opt_out_saved' => 'Der Widerspruch wurde erfasst und gilt sofort.',
        'opt_out_revoked' => 'Der Widerspruch wurde widerrufen.',
        'hitl_approved' => 'Das KI-Ergebnis wurde freigegeben.',
        'hitl_rejected' => 'Das KI-Ergebnis wurde abgelehnt.',
        'redaction_tested' => 'Die Schwärzungsvorschau wurde erstellt. Es wurde kein Modell aufgerufen.',
        'chain_verified' => 'Die Hash-Kette des Registers wurde geprüft.',
        'exported' => 'Das Register wurde exportiert.',
    ],
    'errors' => [
        'no_sovereign_route' => ['title' => 'Keine konforme KI-Route', 'detail' => 'Keine aktive Route erfüllt die Souveränitätsregeln der Datenklasse :class. Die Anfrage wurde blockiert.'],
        'budget_exceeded' => ['title' => 'KI-Budget aufgebraucht', 'detail' => 'Das hart begrenzte Budget (:level) dieses Monats ist aufgebraucht.'],
        'ai_disabled' => ['title' => 'KI-Verarbeitung deaktiviert', 'detail' => 'Das Unternehmen hat die KI-Verarbeitung deaktiviert.'],
        'opted_out' => ['title' => 'Widerspruch gegen KI-Verarbeitung', 'detail' => 'Eine an der Anfrage beteiligte Person (:subject) hat der KI-Verarbeitung widersprochen.'],
        'provider_unavailable' => ['title' => 'KI-Anbieter nicht verfügbar', 'detail' => 'Der Anbieter :provider hat nicht geantwortet. Bitte später erneut versuchen.'],
        'audit_immutable' => ['title' => 'Register nur anhängbar', 'detail' => 'Einträge des KI-Transparenzregisters können weder geändert noch entfernt werden.'],
        'cloud_provider_not_local' => ['title' => 'Ungültige Route', 'detail' => 'Ein Cloud-Anbieter kann nicht als auf Unternehmensinfrastruktur betrieben gekennzeichnet werden.'],
        'unsafe_primary_route' => ['title' => 'Route nicht erlaubt', 'detail' => 'Die primäre Route würde :class-Daten ausserhalb einer souveränen Bereitstellung senden (On-Premise oder CH/EU mit Zero Data Retention).'],
        'unsafe_fallback_route' => ['title' => 'Fallback nicht erlaubt', 'detail' => 'Die Fallback-Route würde :class-Daten ausserhalb einer souveränen Bereitstellung senden (On-Premise oder CH/EU mit Zero Data Retention).'],
        'subject_not_found' => ['title' => 'Subjekt nicht gefunden', 'detail' => 'Das Subjekt (:subject) existiert in diesem Unternehmen nicht.'],
        'hitl_not_pending' => ['title' => 'Prüfung bereits entschieden', 'detail' => 'Dieses KI-Ergebnis wartet nicht auf eine menschliche Entscheidung.'],
        'hitl_notes_required' => ['title' => 'Notizen erforderlich', 'detail' => 'Begründen Sie die Ablehnung des KI-Ergebnisses.'],
        'hitl_required' => ['title' => 'Menschliche Freigabe erforderlich', 'detail' => 'Das KI-Ergebnis muss von einer prüfenden Person freigegeben werden, bevor es Daten ändert.'],
    ],
];
