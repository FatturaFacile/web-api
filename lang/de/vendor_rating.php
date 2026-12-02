<?php

declare(strict_types=1);

return [
    'errors' => [
        'weights_must_sum_to_100' => 'Die Gewichte der vier KPIs müssen genau 100 ergeben.',
        'weight_out_of_range' => 'Jedes Gewicht muss zwischen 0 und 100 liegen.',
        'thresholds_must_descend' => 'Die Schwellenwerte müssen absteigend sein: Klasse A über B über C, alle über 0 und Klasse A höchstens 100.',
        'window_out_of_range' => 'Das gleitende Zeitfenster muss zwischen 1 und 60 Monaten liegen.',
    ],
    'validation' => [
        'weights_required' => 'Die KPI-Gewichte sind erforderlich.',
        'weight_required' => 'Jeder KPI benötigt ein Gewicht.',
        'weight_numeric' => 'Ein Gewicht muss eine Zahl sein.',
        'weight_between' => 'Ein Gewicht muss zwischen 0 und 100 liegen.',
        'thresholds_required' => 'Die Schwellenwerte der Klassen sind erforderlich.',
        'threshold_required' => 'Jede Klasse benötigt einen Schwellenwert.',
        'threshold_numeric' => 'Ein Schwellenwert muss eine Zahl sein.',
        'threshold_between' => 'Ein Schwellenwert muss zwischen 0 und 100 liegen.',
        'window_integer' => 'Das gleitende Zeitfenster muss eine ganze Zahl von Monaten sein.',
        'window_between' => 'Das gleitende Zeitfenster muss zwischen 1 und 60 Monaten liegen.',
    ],
    'tiers' => [
        'A' => ['name' => 'Klasse A', 'meaning' => 'Bevorzugter / strategischer Lieferant'],
        'B' => ['name' => 'Klasse B', 'meaning' => 'Qualifizierter / Standardlieferant'],
        'C' => ['name' => 'Klasse C', 'meaning' => 'Bedingt / unter Beobachtung'],
        'BLOCKED' => ['name' => 'Gesperrt', 'meaning' => 'Punktzahl unter dem Minimum oder kritische Compliance-Sperre'],
    ],
    'kpis' => [
        'delivery' => ['name' => 'Liefertreue (OTIF)', 'description' => 'Anteil der Bestellzeilen, die pünktlich und vollständig gegenüber zugesagtem Termin und zugesagter Menge geliefert wurden.'],
        'quality' => ['name' => 'Qualität der Wareneingänge', 'description' => 'Anteil der nach der Prüfung angenommenen Ware, vermindert durch Abweichungsberichte (NCR).'],
        'price' => ['name' => 'Preiswettbewerbsfähigkeit', 'description' => 'Bestellte und fakturierte Preise gegenüber Preisliste und Bestellung.'],
        'compliance' => ['name' => 'Dokumente und Compliance', 'description' => 'Anteil der erforderlichen Dokumente, die genehmigt und nicht abgelaufen sind.'],
    ],
    'hints' => [
        'WEAKEST_KPI' => 'Der KPI, der Sie die meisten Punkte kostet, ist ":kpi" (:value von 100, :points_lost Punkte verloren).',
        'TIP_DELIVERY' => 'Liefern Sie die zugesagte Menge zum zugesagten Termin und bestätigen Sie Termine und Mengen auf der Bestellung.',
        'TIP_QUALITY' => 'Verringern Sie zurückgewiesene Ware und Abweichungsberichte: Prüfen Sie die Ware vor dem Versand.',
        'TIP_PRICE' => 'Fakturieren Sie zum bestellten Einzelpreis und halten Sie Ihre Preisliste aktuell.',
        'TIP_COMPLIANCE' => 'Laden Sie fehlende oder abgelaufene Dokumente hoch und halten Sie sie gültig.',
        'COMPLIANCE_BLOCKED' => 'Ihre Akte ist gesperrt: Das Pflichtdokument ":document" ist :reason.',
        'DOCUMENT_EXPIRING' => 'Das Dokument ":document" läuft am :date ab (in :days Tagen): Laden Sie die Erneuerung hoch.',
        'KEEP_UP' => 'Kein Handlungsbedarf: weiter so.',
    ],
    'reasons' => ['missing' => 'nicht vorhanden', 'rejected' => 'abgelehnt', 'expired' => 'abgelaufen'],
    'notification' => [
        'downgraded' => [
            'subject' => 'Lieferantenbewertung gesunken: :supplier',
            'body' => 'Die Lieferantenbewertung von :supplier hat sich von :previous auf :tier geändert (Punktzahl :score).',
        ],
    ],
];
