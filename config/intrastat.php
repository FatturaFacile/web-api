<?php

declare(strict_types=1);

return [
    /*
    | Transmission of the INTRA telematic file to the customs telematic service (ADM). `sandbox` accepts every file locally
    | and assigns a test protocol (nothing leaves the application); `adm` delivers the file to the configured endpoint.
    | Production credentials belong in the environment, never in the repository.
    */
    'transmission' => [
        'default' => env('INTRASTAT_TRANSMISSION_CHANNEL', 'sandbox'),

        'adm' => [
            // https (POST of the file) or sftp (upload to a drop directory).
            'driver' => env('INTRASTAT_ADM_DRIVER', 'https'),
            'timeout' => (int) env('INTRASTAT_ADM_TIMEOUT', 30),

            'https' => [
                'url' => env('INTRASTAT_ADM_URL'),
                // none, bearer or basic.
                'auth' => env('INTRASTAT_ADM_AUTH', 'none'),
                'token' => env('INTRASTAT_ADM_TOKEN'),
                'username' => env('INTRASTAT_ADM_USERNAME'),
                'password' => env('INTRASTAT_ADM_PASSWORD'),
                'client_certificate' => env('INTRASTAT_ADM_CLIENT_CERT'),
                'client_key' => env('INTRASTAT_ADM_CLIENT_KEY'),
                // Where the protocol is read in the response: a JSON key, or a regular expression with one capture group.
                'protocol_json_key' => env('INTRASTAT_ADM_PROTOCOL_KEY', 'protocol'),
                'protocol_regex' => env('INTRASTAT_ADM_PROTOCOL_REGEX'),
            ],

            'sftp' => [
                'host' => env('INTRASTAT_ADM_SFTP_HOST'),
                'port' => (int) env('INTRASTAT_ADM_SFTP_PORT', 22),
                'username' => env('INTRASTAT_ADM_SFTP_USERNAME'),
                'password' => env('INTRASTAT_ADM_SFTP_PASSWORD'),
                'private_key' => env('INTRASTAT_ADM_SFTP_PRIVATE_KEY'),
                'passphrase' => env('INTRASTAT_ADM_SFTP_PASSPHRASE'),
                'root' => env('INTRASTAT_ADM_SFTP_ROOT', '/'),
            ],
        ],
    ],
];
