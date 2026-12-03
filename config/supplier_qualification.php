<?php

declare(strict_types=1);

return [

    /*
    | Roles of the company who receive the document expiry alerts and the blocking alerts (members of the tenant with one
    | of these roles). Purchasing and quality managers are the owners of the supplier dossier.
    */
    'internal_recipient_roles' => ['owner', 'admin', 'purchasing', 'procurement_manager', 'quality'],

    /*
    | Emergency override of the compliance block: the longest period an override may last, in days.
    */
    'override_max_days' => 90,

    /*
    | Passwordless login of the supplier portal users. The code and the magic link of a login expire after
    | code_ttl_minutes and die after max_attempts wrong codes; a mailbox gets at most max_requests_per_hour codes per
    | hour. A session lasts session_hours since the login.
    */
    'login' => [
        'code_ttl_minutes' => 10,
        'max_attempts' => 5,
        'max_requests_per_hour' => 5,
        'session_hours' => 12,
        'link_path' => '/login',
    ],

    /*
    | Second factor of the portal users: issuer shown in authenticator apps.
    */
    'two_factor' => [
        'issuer' => 'FatturaFacile Supplier Portal',
    ],

];
