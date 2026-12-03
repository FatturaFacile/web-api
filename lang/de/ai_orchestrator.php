<?php

declare(strict_types=1);

/**
 * Texte der API des KI-Orchestrators (Mod 119 / Issue #365). Die Bezeichnungen der Konsole stehen im Übersetzungsspeicher (Gruppe AI_ORCH).
 *
 * @return array<string, array<string, string>>
 */
return [
    'messages' => [
        'listed' => 'KI-Routing-Richtlinien geladen.',
        'policy_saved' => 'KI-Routing-Richtlinie gespeichert.',
        'connectivity_tested' => 'Verbindungstest abgeschlossen.',
        'residency_saved' => 'Datenresidenz-Modus gespeichert.',
        'budget_saved' => 'Monatliches KI-Budget gespeichert.',
        'consumption' => 'KI-Verbrauch und -Kosten geladen.',
        'dispatched' => 'KI-Anfrage abgeschlossen.',
        'rag_indexed' => 'Datensatz für die Wissenssuche indexiert.',
        'rag_searched' => 'Wissenssuche abgeschlossen.',
    ],
    'errors' => [
        'tenant_not_found' => 'Das Unternehmen existiert nicht.',
        'routing_policy_missing' => 'Für :capability ist keine aktive KI-Routing-Richtlinie konfiguriert.',
        'residency_blocked' => 'Der Datenresidenz-Modus :mode erlaubt den Anbieter :provider nicht.',
        'residency_conflicts' => 'Der Modus :mode kann nicht angewendet werden: Diese Funktionen nutzen noch einen nicht erlaubten Anbieter: :capabilities.',
        'budget_exceeded' => 'Das monatliche KI-Budget ist aufgebraucht (:spent von :cap :currency) und kein lokales Modell kann übernehmen.',
        'budget_cap_invalid' => 'Das Monatsbudget muss ein positiver Betrag mit höchstens zwei Dezimalstellen sein.',
        'provider_unavailable' => 'Der KI-Anbieter :provider ist vorübergehend nicht verfügbar.',
        'provider_auth_failed' => 'Der KI-Anbieter :provider hat die Zugangsdaten abgelehnt.',
        'model_not_found' => 'Der KI-Anbieter :provider kennt das konfigurierte Modell nicht.',
        'provider_error' => 'Der KI-Anbieter :provider hat einen Fehler zurückgegeben.',
        'provider_bad_response' => 'Der KI-Anbieter :provider hat eine unerwartete Antwort geliefert.',
        'provider_not_supported' => 'Der KI-Anbieter :provider wird nicht unterstützt.',
        'capability_not_supported' => 'Der Anbieter :provider kann die Funktion :capability nicht bedienen.',
        'api_key_required' => 'Der Anbieter :provider benötigt einen API-Schlüssel.',
        'endpoint_invalid' => 'Die Endpunkt-URL ist ungültig: http(s) verwenden, keine Zugangsdaten in der URL und https für einen Cloud-Anbieter.',
        'fallback_same_as_primary' => 'Der Fallback muss sich vom primären Anbieter, Modell oder Endpunkt unterscheiden.',
        'prompt_required' => 'Ein Prompt ist erforderlich.',
        'vision_input_required' => 'Für die Dokumentenerkennung ist mindestens ein Bild erforderlich.',
        'embedding_input_required' => 'Für Embeddings ist mindestens ein Text erforderlich.',
        'embedding_empty' => 'Der Anbieter hat ein leeres Embedding geliefert.',
        'embedding_dimension_exceeded' => 'Das Embedding hat :dimension Dimensionen, mehr als die :maximum des Index.',
        'rag_entity_invalid' => 'Typ oder ID des Datensatzes ist ungültig.',
        'rag_permission_invalid' => 'Die erforderliche Berechtigung ist kein gültiger Berechtigungsname.',
        'rag_too_many_chunks' => 'Der Text ist zu lang: Er würde mehr als :maximum Abschnitte benötigen.',
    ],
];
