<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Dati del motore fiscale caricati.',
        'loaded' => 'Dati del motore fiscale caricati.',
        'created' => 'Regola fiscale creata.',
        'updated' => 'Regola fiscale aggiornata.',
        'deleted' => 'Regola fiscale eliminata.',
        'preflight_done' => 'Il documento è stato verificato rispetto al suo schema.',
    ],
    'errors' => [
        'unsupported_country' => 'Nessun motore fiscale disponibile per il paese :country.',
        'rule_not_found' => 'Nessuna regola :type :code valida in :country il :date.',
        'rule_period_overlap' => 'Una regola :type :code per :country copre già una parte di questo periodo.',
        'unknown_xml_schema' => 'Lo schema XML :schema non è registrato.',
        'xml_schema_undetected' => 'Lo schema del documento non è stato riconosciuto: indicare l’identificativo dello schema.',
        'xml_schema_invalid' => 'Il documento non è conforme allo schema :schema (:count violazioni, la prima: :first).',
        'xml_malformed' => 'Il documento non è un XML ben formato.',
        'xml_doctype_refused' => 'I documenti con dichiarazione DOCTYPE o entità sono rifiutati.',
        'xsd_validation_failed' => 'Il documento non è conforme allo schema.',
        'pain_version_unsupported' => 'Il namespace ISO 20022 :namespace non è una versione pain.001 supportata.',
        'xbrl_schema_ref_missing' => 'L’istanza XBRL non ha uno schemaRef verso il punto di ingresso della tassonomia.',
        'xbrl_schema_ref_href_missing' => 'Lo schemaRef XBRL non ha xlink:href.',
        'xbrl_context_missing' => 'L’istanza XBRL non ha alcun contesto.',
        'xbrl_fact_context' => 'Il fatto :fact fa riferimento al contesto sconosciuto ":context".',
        'xbrl_fact_unit' => 'Il fatto :fact fa riferimento all’unità sconosciuta ":unit".',
    ],
];
