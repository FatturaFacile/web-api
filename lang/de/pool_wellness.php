<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'installation_saved' => 'Die Anlage wurde gespeichert.',
        'installation_deleted' => 'Die Anlage wurde gelöscht.',
        'asset_saved' => 'Das Gerät des Technikraums wurde gespeichert.',
        'asset_deleted' => 'Das Gerät des Technikraums wurde entfernt.',
        'contract_saved' => 'Der Saisonvertrag wurde gespeichert.',
        'rule_saved' => 'Die Dosierregel wurde gespeichert.',
        'evaluated' => 'Die Wasserprobe wurde ausgewertet.',
        'log_saved' => 'Die Wasserprobe wurde protokolliert.',
        'payload_ingested' => 'Die Photometerdaten wurden als Wasseranalyse importiert.',
        'campaign_previewed' => 'Die Kampagnenvorschau wurde berechnet.',
        'campaign_created' => 'Die Einsätze der Kampagne wurden geplant.',
        'visit_updated' => 'Der Einsatz wurde aktualisiert.',
        'visit_completed' => 'Der Einsatz wurde abgeschlossen, der Fahrzeugbestand abgebucht und die verrechenbaren Positionen vorbereitet.',
        'entry_saved' => 'Der Registereintrag wurde gespeichert.',
    ],
    'errors' => [
        'installation_not_found' => 'Anlage nicht gefunden.',
        'asset_not_found' => 'Gerät des Technikraums nicht gefunden.',
        'contract_not_found' => 'Saisonvertrag nicht gefunden.',
        'rule_not_found' => 'Dosierregel nicht gefunden.',
        'visit_not_found' => 'Einsatz nicht gefunden.',
        'global_rule_read_only' => 'Die globalen Dosierregeln können nicht geändert werden: eine Firmenregel mit niedrigerer Prioritätsnummer hinzufügen.',
        'installation_has_open_visits' => 'Die Anlage hat geplante Einsätze: zuerst stornieren.',
        'visit_not_open' => 'Der Einsatz ist bereits abgeschlossen oder storniert.',
        'van_warehouse_required' => 'Das Fahrzeuglager wählen, aus dem die Produkte entnommen werden.',
        'invalid_photo' => 'Das Foto muss ein JPEG-, PNG- oder WebP-Bild innerhalb der Grössenbeschränkung sein.',
        'volume_required' => 'Das Beckenvolumen in Kubikmetern ist erforderlich.',
        'unrecognized_payload' => 'In den empfangenen Daten wurde kein bekannter Parameter gefunden.',
        'invalid_window' => 'Der Kampagnenzeitraum ist ungültig: das Enddatum darf nicht vor dem Startdatum liegen und der Zeitraum ist begrenzt.',
    ],
];
