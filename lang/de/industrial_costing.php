<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'saved' => 'Gespeichert.',
        'deleted' => 'Gelöscht.',
        'synced' => 'Treiber aus dem ERP synchronisiert.',
        'simulated' => 'BAB-Simulation abgeschlossen.',
        'closed' => 'Periode abgeschlossen und Betriebsbuchungen verbucht.',
        'computed' => 'ABC-Kosten berechnet.',
        'generated' => 'Bewertung erstellt.',
    ],
    'errors' => [
        'reciprocal_matrix_singular' => 'Die reziproke Matrix hat keine Lösung: die Hilfsstellen verrechnen ihre Kosten im Kreis ohne Ausgang zur Produktion.',
        'period_already_closed' => 'Die Periode :month/:year ist mit dieser Methodik bereits abgeschlossen.',
        'no_production_center' => 'Mindestens eine aktive Hauptkostenstelle der Produktion ist erforderlich.',
        'cost_center_cycle' => 'Die gewählte übergeordnete Stelle würde einen Zyklus in der Hierarchie erzeugen.',
        'cost_center_has_children' => 'Die Kostenstelle hat untergeordnete Stellen.',
        'cost_center_in_use' => 'Die Kostenstelle erscheint in Periodenergebnissen und kann nicht gelöscht werden.',
        'global_driver_read_only' => 'Die Standardtreiber sind schreibgeschützt.',
        'matrix_self_allocation' => 'Eine Stelle kann keine Kosten auf sich selbst umlegen.',
        'run_not_found' => 'Kein BAB-Lauf für die Periode gefunden.',
        'valuation_not_found' => 'Keine Bewertung für die Periode erstellt.',
        'unsupported_export_format' => 'Nicht unterstütztes Exportformat.',
        'invalid_export_request' => 'Jahr, Monat, Methodik und Format (csv, xlsx, pdf, json) sind erforderlich.',
    ],
    'enums' => [
        'item_type' => [
            'WIP_SEMILAVORATO' => 'Halbfabrikat (WIP)',
            'FINISHED_GOOD' => 'Fertigfabrikat',
        ],
    ],
    'export' => [
        'product_label' => 'Artikel',
        'item_type' => 'Art',
        'quantity' => 'Menge',
        'completion_percentage' => 'Fertigstellungsgrad %',
        'direct_cost_component' => 'Einzelkostenanteil',
        'indirect_industrial_overhead_component' => 'Aktivierte Fertigungsgemeinkosten',
        'excluded_sub_activity_cost' => 'Leerkosten der Unterbeschäftigung (ausgeschlossen)',
        'excluded_admin_commercial_cost' => 'Verwaltungs- und Vertriebskosten (ausgeschlossen)',
        'unit_valuation' => 'Wert je Einheit',
        'total_valuation' => 'Gesamtwert',
        'title_IT_OIC13' => 'Bestandesbewertung nach OIC 13 — :month/:year',
        'title_CH_BAB_FER' => 'Bestandesbewertung nach OR / Swiss GAAP FER (Herstellkosten) — :month/:year',
    ],
];
