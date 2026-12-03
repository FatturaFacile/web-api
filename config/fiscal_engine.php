<?php

declare(strict_types=1);

return [
    /*
     * Preventive XML schema pipeline: documents are validated before they are signed or transmitted.
     * disabled_schemas lists schema identifiers (fatturapa, lipe, suissetax, ebill, pain.001, pain.008, pagopa-rt, pagopa-fdr, xbrl)
     * that are skipped, for an emergency switch-off of one validator without a deploy.
     */
    'preflight' => [
        'enabled' => (bool) env('FISCAL_ENGINE_PREFLIGHT_ENABLED', true),
        'disabled_schemas' => array_values(array_filter(array_map('trim', explode(',', (string) env('FISCAL_ENGINE_PREFLIGHT_DISABLED_SCHEMAS', ''))))),
    ],

    /*
     * RFC 3161 time-stamp on the SDI signatures (CAdES-T / XAdES-T). Off by default: the stamp needs a configured
     * time-stamp authority (document trust settings) and a failed stamp stops the transmission.
     */
    'signature_timestamp' => [
        'enabled' => (bool) env('FISCAL_ENGINE_SIGNATURE_TIMESTAMP', false),
    ],
];
