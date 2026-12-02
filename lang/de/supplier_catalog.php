<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'import_queued' => 'Die Preisliste wurde hochgeladen, der Import läuft im Hintergrund.',
        'import_deleted' => 'Der Import und die hochgeladene Datei wurden gelöscht.',
        'rule_saved' => 'Die Rabattregel wurde gespeichert, die Artikel des Lieferanten werden neu bewertet.',
        'rule_deleted' => 'Die Rabattregel wurde gelöscht, die Artikel des Lieferanten werden neu bewertet.',
        'item_promoted' => 'Der Artikel wurde zu einem neuen Produkt befördert.',
        'item_linked' => 'Der Artikel wurde mit einem bestehenden Produkt verknüpft.',
        'comparison_ready' => 'Der Preisvergleich ist bereit.',
        'purchase_orders_created' => 'Die Bestellentwürfe wurden erstellt.',
        'margins_recalculated' => 'Die Verkaufspreise wurden neu berechnet.',
    ],
    'errors' => [
        'file_unreadable' => 'Die hochgeladene Preisliste kann nicht gelesen werden.',
        'supplier_not_found' => 'Der Lieferant existiert im aktiven Unternehmen nicht.',
        'import_in_progress' => 'Der Import läuft noch und kann nicht gelöscht werden.',
        'format_not_resolved' => 'Das Format der Preisliste konnte nicht bestimmt werden.',
        'invalid_xml' => 'Die XML-Preisliste ist fehlerhaft: :detail',
        'missing_sku_column' => 'Die Preisliste hat keine Spalte für die Artikelnummer des Lieferanten.',
        'missing_price_column' => 'Die Preisliste hat keine Preisspalte.',
        'item_not_found' => 'Ein Katalogartikel existiert im aktiven Unternehmen nicht.',
        'source_not_found' => 'Das Quelldokument der Materialzeilen wurde nicht gefunden.',
        'no_material_lines' => 'Fügen Sie mindestens eine Materialzeile hinzu oder wählen Sie ein Quelldokument.',
        'exchange_rate_missing' => 'Für die Währung :currency gibt es keinen Wechselkurs.',
    ],
];
