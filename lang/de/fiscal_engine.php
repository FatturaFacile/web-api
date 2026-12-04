<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Daten der Steuer-Engine geladen.',
        'loaded' => 'Daten der Steuer-Engine geladen.',
        'created' => 'Steuerregel erstellt.',
        'updated' => 'Steuerregel aktualisiert.',
        'deleted' => 'Steuerregel gelöscht.',
        'preflight_done' => 'Das Dokument wurde gegen sein Schema geprüft.',
    ],
    'errors' => [
        'unsupported_country' => 'Für das Land :country ist keine Steuer-Engine verfügbar.',
        'rule_not_found' => 'Keine Regel :type :code ist in :country am :date gültig.',
        'rule_period_overlap' => 'Eine Regel :type :code für :country deckt bereits einen Teil dieses Zeitraums ab.',
        'unknown_xml_schema' => 'Das XML-Schema :schema ist nicht registriert.',
        'xml_schema_undetected' => 'Das Schema des Dokuments wurde nicht erkannt: bitte die Schema-Kennung angeben.',
        'xml_schema_invalid' => 'Das Dokument entspricht nicht dem Schema :schema (:count Verstösse, erster: :first).',
        'xml_malformed' => 'Das Dokument ist kein wohlgeformtes XML.',
        'xml_doctype_refused' => 'Dokumente mit DOCTYPE- oder Entity-Deklaration werden abgelehnt.',
        'xsd_validation_failed' => 'Das Dokument entspricht nicht dem Schema.',
        'pain_version_unsupported' => 'Der ISO-20022-Namespace :namespace ist keine unterstützte pain.001-Version.',
        'xbrl_schema_ref_missing' => 'Die XBRL-Instanz hat keine schemaRef auf den Einstiegspunkt der Taxonomie.',
        'xbrl_schema_ref_href_missing' => 'Die XBRL-schemaRef hat kein xlink:href.',
        'xbrl_context_missing' => 'Die XBRL-Instanz hat keinen Kontext.',
        'xbrl_fact_context' => 'Der Fakt :fact verweist auf den unbekannten Kontext «:context».',
        'xbrl_fact_unit' => 'Der Fakt :fact verweist auf die unbekannte Einheit «:unit».',
    ],
];
