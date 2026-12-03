<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Fiscal engine data loaded.',
        'loaded' => 'Fiscal engine data loaded.',
        'created' => 'Fiscal rule created.',
        'updated' => 'Fiscal rule updated.',
        'deleted' => 'Fiscal rule deleted.',
        'preflight_done' => 'The document was checked against its schema.',
    ],
    'errors' => [
        'unsupported_country' => 'No fiscal engine is available for the country :country.',
        'rule_not_found' => 'No :type rule :code is valid in :country on :date.',
        'rule_period_overlap' => 'A :type rule :code for :country already covers part of this period.',
        'unknown_xml_schema' => 'The XML schema :schema is not registered.',
        'xml_schema_undetected' => 'The schema of the document could not be recognised: pass the schema identifier.',
        'xml_schema_invalid' => 'The document does not comply with the :schema schema (:count violations, first: :first).',
        'xml_malformed' => 'The document is not well-formed XML.',
        'xml_doctype_refused' => 'Documents with a DOCTYPE or entity declaration are refused.',
        'xsd_validation_failed' => 'The document does not comply with the schema.',
        'pain_version_unsupported' => 'The ISO 20022 namespace :namespace is not a supported pain.001 version.',
        'xbrl_schema_ref_missing' => 'The XBRL instance has no schemaRef to the taxonomy entry point.',
        'xbrl_schema_ref_href_missing' => 'The XBRL schemaRef has no xlink:href.',
        'xbrl_context_missing' => 'The XBRL instance has no context.',
        'xbrl_fact_context' => 'The fact :fact refers to the unknown context ":context".',
        'xbrl_fact_unit' => 'The fact :fact refers to the unknown unit ":unit".',
    ],
];
