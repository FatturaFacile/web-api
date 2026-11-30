<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Conditional access (Mod 114)
|--------------------------------------------------------------------------
|
| The tenant security policy can restrict access to a list of countries and of IP networks (CIDR). The network is
| matched against the client address the framework resolved (trusted proxies apply). The country is read from a header
| set by the edge (CDN, load balancer or GeoIP-aware reverse proxy): a header is only a fact when the edge sets it and
| strips what the client sent, so it is trusted only when `trust_country_headers` is on.
|
*/

return [
    // Headers that carry the ISO 3166-1 alpha-2 country of the client, in order of preference.
    'country_headers' => ['CF-IPCountry', 'CloudFront-Viewer-Country', 'X-Geo-Country'],

    'trust_country_headers' => (bool) env('CONDITIONAL_ACCESS_TRUST_COUNTRY_HEADERS', false),

    // What to do with a request whose country cannot be resolved while the tenant restricts countries: `deny` or `allow`.
    // Loopback and private addresses (office networks, VPN, development) are never judged by country.
    'unknown_country' => env('CONDITIONAL_ACCESS_UNKNOWN_COUNTRY', 'deny'),
];
