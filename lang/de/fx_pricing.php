<?php

declare(strict_types=1);

/*
| Texte der API für die dynamischen Mehrwährungs-Preislisten (Issue #455): Erfolgsmeldungen, Fachfehler (als RFC-7807-Probleme, der stabile Code
| wird vom Client als FXP.ERR.<code> übersetzt) und die Benachrichtigung über das Verlassen des Wechselkurskorridors.
*/

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'shown' => 'Datensatz erfolgreich abgerufen.',
        'profile_saved' => 'Rundungsprofil gespeichert.',
        'profile_deleted' => 'Rundungsprofil gelöscht.',
        'rounding_previewed' => 'Rundung berechnet.',
        'price_list_saved' => 'Preisliste gespeichert.',
        'price_list_deleted' => 'Preisliste gelöscht.',
        'item_saved' => 'Preislistenposition gespeichert.',
        'items_generated' => 'Preislistenpositionen erzeugt.',
        'override_reset' => 'Manuelle Anpassung entfernt: Die Position hat wieder den berechneten Preis.',
        'item_deleted' => 'Position aus der Preisliste entfernt.',
        'corridor_saved' => 'Wechselkurskorridor gespeichert.',
        'no_corridor' => 'Die Preisliste hat keinen Wechselkurskorridor.',
        'corridor_evaluated' => 'Wechselkurskorridor ausgewertet.',
        'proposal_dismissed' => 'Neupreisungsvorschlag verworfen.',
        'reprice_previewed' => 'Vorschau der Neupreisung berechnet.',
        'repriced' => 'Preisliste auf den neuen Wechselkurs umgepreist.',
        'margin_evaluated' => 'Marge zum heutigen Kassakurs bewertet.',
        'margin_unlocked' => 'Margenwarnung freigegeben.',
        'margin_rejected' => 'Margenwarnung abgelehnt.',
    ],

    'errors' => [
        'rounding_tier_invalid' => 'Eine Rundungsstufe verwendet eine ungültige Strategie (:strategy).',
        'rounding_tier_range' => 'Bei einer Rundungsstufe liegt die Obergrenze (:to) nicht über der Untergrenze (:from).',
        'rounding_tier_overlap' => 'Die Rundungsstufen überschneiden sich.',
        'rounding_step_required' => 'Die Rundungsschrittweite ist erforderlich und muss grösser als null sein.',
        'rounding_profile_in_use' => 'Das Profil wird von mindestens einer Preisliste verwendet und kann nicht gelöscht werden.',
        'rounding_profile_read_only' => 'Die mitgelieferten Profile sind schreibgeschützt: Duplizieren Sie es, um es zu ändern.',
        'same_currency' => 'Basiswährung und Zielwährung müssen verschieden sein.',
        'fx_rate_invalid' => 'Der Wechselkurs muss grösser als null sein.',
        'base_price_list_required' => 'Bei Kopplung an eine Basispreisliste muss die Preisliste gewählt werden.',
        'validity_range_invalid' => 'Das Gültigkeitsende liegt vor dem Beginn.',
        'code_taken' => 'Eine Preisliste mit dem Code :code existiert bereits.',
        'price_invalid' => 'Der Preis muss grösser als null sein.',
        'item_exists' => 'Das Produkt ist bereits in der Preisliste.',
        'no_base_amount' => 'Für das Produkt gibt es keine Preisbasis (Basisliste, Kosten oder aktueller Wechselkurs).',
        'fx_rate_unavailable' => 'Für das Währungspaar :pair ist kein aktueller Wechselkurs verfügbar.',
        'currency_unsupported' => 'Die Währung wird von den dynamischen Preislisten nicht unterstützt (:from, :to).',
        'price_list_not_found' => 'Preisliste nicht gefunden.',
        'proposal_not_pending' => 'Der Vorschlag wurde bereits bearbeitet.',
        'override_reason_required' => 'Die Begründung für die Freigabe ist erforderlich (mindestens :min Zeichen).',
        'margin_below_minimum' => ':lines Zeile(n) unter der Mindestmarge (tiefste :margin% gegenüber :minimum% zum Kassakurs :rate): Eine Freigabe durch die Leitung mit der Berechtigung approve-margin-override ist erforderlich.',
    ],

    'notifications' => [
        'breach' => [
            'subject' => 'Wechselkurskorridor verlassen: Preisliste :code (:pair)',
            'body' => 'Der Kassakurs :spot von :pair liegt seit :days aufeinanderfolgenden Tagen ausserhalb des Korridors um den Referenzkurs :reference (Abweichung :deviation%). Ein Neupreisungsvorschlag wartet auf Ihre Prüfung.',
            'action' => 'Öffnen Sie die Preisliste, um die geführte Neupreisung anzusehen und anzuwenden.',
        ],
    ],
];
