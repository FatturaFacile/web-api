<?php

declare(strict_types=1);

use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Domain\Compliance\ItalyGaranteSysAdminStrategy;
use Modules\SiemAccessLogs\Domain\Compliance\SwitzerlandNlpdJournalisationStrategy;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;
use Modules\SiemAccessLogs\Domain\Services\HashChain;
use Modules\SiemAccessLogs\Domain\Services\ImpossibleTravelDetector;
use Modules\SiemAccessLogs\Domain\Services\PiiRedactor;
use Modules\SiemAccessLogs\Infrastructure\GeoIp\ConfiguredGeoIpResolver;
use Modules\SiemAccessLogs\Support\ClientContext;

test('the hash chain is deterministic and ignores the order of the keys', function (): void {
    $chain = new HashChain;

    $a = $chain->hash(HashChain::GENESIS, ['b' => 1, 'a' => ['y' => 2, 'x' => 3]]);
    $b = $chain->hash(HashChain::GENESIS, ['a' => ['x' => 3, 'y' => 2], 'b' => 1]);

    expect($a)->toBe($b)
        ->and($a)->toMatch('/^[0-9a-f]{64}$/')
        ->and($chain->hash(str_repeat('1', 64), ['b' => 1, 'a' => ['y' => 2, 'x' => 3]]))->not->toBe($a)
        ->and($chain->hash(HashChain::GENESIS, ['a' => 2]))->not->toBe($chain->hash(HashChain::GENESIS, ['a' => 3]));
});

test('the hash chain keeps the order of a list', function (): void {
    $chain = new HashChain;

    expect($chain->hash(HashChain::GENESIS, ['l' => [1, 2]]))->not->toBe($chain->hash(HashChain::GENESIS, ['l' => [2, 1]]));
});

test('impossible travel flags Zurich to Tokyo in ten minutes and accepts Zurich to Bern in an hour', function (): void {
    $detector = new ImpossibleTravelDetector(900, 50);

    $tokyo = $detector->assess(47.3769, 8.5417, 0, 35.6762, 139.6503, 600);
    $bern = $detector->assess(47.3769, 8.5417, 0, 46.9480, 7.4474, 3600);

    expect($tokyo)->not->toBeNull()
        ->and($tokyo['distance_km'])->toBeGreaterThan(9000)
        ->and($tokyo['speed_kmh'])->toBeGreaterThan(900)
        ->and($bern)->toBeNull();
});

test('impossible travel ignores a distance below the geolocation accuracy and a realistic flight', function (): void {
    $detector = new ImpossibleTravelDetector(900, 50);

    // 30 km in one second is faster than any plane, but below the minimum distance of the city level geolocation.
    expect($detector->assess(47.3769, 8.5417, 0, 47.1, 8.5417, 1))->toBeNull()
        // Zurich to Tokyo in 14 hours: about 690 km/h.
        ->and($detector->assess(47.3769, 8.5417, 0, 35.6762, 139.6503, 14 * 3600))->toBeNull();
});

test('the great-circle distance is symmetric and zero for the same point', function (): void {
    $detector = new ImpossibleTravelDetector;

    expect($detector->distanceKm(47.3769, 8.5417, 47.3769, 8.5417))->toBe(0.0)
        ->and(round($detector->distanceKm(47.3769, 8.5417, 41.9028, 12.4964)))->toBe(round($detector->distanceKm(41.9028, 12.4964, 47.3769, 8.5417)));
});

test('the redactor removes passwords, bearer and JWT tokens, API keys and authorization headers', function (): void {
    $redactor = new PiiRedactor;
    $jwt = 'eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0.dBjftJeZ4CVPmB92K27uhbUJU1p1r_wW1gFWFOEjXk';

    $text = $redactor->redactString("login password=hunter2 failed; header Authorization: Bearer abcdefghijkl123456 jwt {$jwt} api_key: sk_live_abcdef token=\"xyz\"");

    expect($text)->not->toContain('hunter2')->not->toContain('abcdefghijkl123456')->not->toContain($jwt)->not->toContain('sk_live_abcdef')->not->toContain('xyz')
        ->and($text)->toContain('[REDACTED]');
});

test('the redactor masks IBAN with a valid checksum only', function (): void {
    $redactor = new PiiRedactor;

    expect($redactor->redactString('to CH9300762011623852957 and IT60X0542811101000000123456 and DE89 3704 0044 0532 0130 00'))
        ->toBe('to [REDACTED:IBAN] and [REDACTED:IBAN] and [REDACTED:IBAN]')
        ->and($redactor->redactString('order AB12 not an iban'))->toBe('order AB12 not an iban')
        ->and($redactor->isValidIban('CH9300762011623852958'))->toBeFalse();
});

test('the redactor masks AHV, Codice Fiscale and payment cards', function (): void {
    $redactor = new PiiRedactor;

    expect($redactor->redactString('AHV 756.1234.5678.97'))->toBe('AHV [REDACTED:AVS]')
        ->and($redactor->redactString('CF RSSMRA85T10A562S'))->toBe('CF [REDACTED:CF]')
        ->and($redactor->redactString('card 4111 1111 1111 1111'))->toBe('card [REDACTED:PAN]')
        ->and($redactor->redactString('number 4111 1111 1111 1112'))->toBe('number 4111 1111 1111 1112');
});

test('the redactor scrubs nested arrays by key and by content', function (): void {
    $clean = (new PiiRedactor)->redactArray([
        'user' => 'anna', 'password' => 'secret', 'headers' => ['Authorization' => 'Bearer abc', 'accept' => 'json'],
        'note' => 'refund to CH9300762011623852957', 'count' => 3, 'list' => ['token=abcdef'],
    ]);

    expect($clean['password'])->toBe(PiiRedactor::MASK)
        ->and($clean['headers']['Authorization'])->toBe(PiiRedactor::MASK)
        ->and($clean['headers']['accept'])->toBe('json')
        ->and($clean['note'])->toBe('refund to [REDACTED:IBAN]')
        ->and($clean['count'])->toBe(3)
        ->and($clean['list'][0])->toBe('token=[REDACTED]')
        ->and($clean['user'])->toBe('anna');
});

test('the compliance strategies carry the retention and the sections of their regime', function (): void {
    $italy = new ItalyGaranteSysAdminStrategy;
    $switzerland = new SwitzerlandNlpdJournalisationStrategy;

    expect($italy->jurisdiction())->toBe('IT')
        ->and($italy->minimumRetentionMonths())->toBe(6)
        ->and($italy->isRetentionSatisfied(5))->toBeFalse()
        ->and($italy->isRetentionSatisfied(6))->toBeTrue()
        ->and($italy->coversPersonalDataJournal())->toBeFalse()
        ->and($italy->regulation())->toContain('Garante')
        ->and($switzerland->jurisdiction())->toBe('CH')
        ->and($switzerland->coversPersonalDataJournal())->toBeTrue()
        ->and($switzerland->packageSections())->toContain('personal_data_journal')
        ->and($switzerland->regulation())->toContain('nLPD');
});

test('the client platform comes from the declared header, then from the user agent', function (): void {
    $declared = Request::create('/', 'GET', [], [], [], ['HTTP_X_CLIENT_PLATFORM' => 'wpf']);
    $browser = Request::create('/', 'GET', [], [], [], ['HTTP_USER_AGENT' => 'Mozilla/5.0 (X11) Firefox/130.0']);
    $flutter = Request::create('/', 'GET', [], [], [], ['HTTP_USER_AGENT' => 'Dart/3.5 (dart:io)']);
    $script = Request::create('/', 'GET', [], [], [], ['HTTP_USER_AGENT' => 'curl/8.4']);

    expect(ClientContext::platform($declared))->toBe(ClientPlatform::WpfDesktop)
        ->and(ClientContext::platform($browser))->toBe(ClientPlatform::Web)
        ->and(ClientContext::platform($flutter))->toBe(ClientPlatform::FlutterMobile)
        ->and(ClientContext::platform($script))->toBe(ClientPlatform::PublicApi)
        ->and(ClientContext::platform(null))->toBe(ClientPlatform::PublicApi);
});

test('the attempted e-mail is masked and the fingerprint is stable per device', function (): void {
    $one = Request::create('/', 'GET', [], [], [], ['HTTP_USER_AGENT' => 'Mozilla/5.0 Chrome', 'HTTP_ACCEPT_LANGUAGE' => 'it']);
    $two = Request::create('/', 'GET', [], [], [], ['HTTP_USER_AGENT' => 'Mozilla/5.0 Chrome', 'HTTP_ACCEPT_LANGUAGE' => 'it']);
    $other = Request::create('/', 'GET', [], [], [], ['HTTP_USER_AGENT' => 'Mozilla/5.0 Safari', 'HTTP_ACCEPT_LANGUAGE' => 'it']);

    expect(ClientContext::maskEmail('Mario.Rossi@Example.ch'))->toBe('m***@example.ch')
        ->and(ClientContext::maskEmail('no-at-sign'))->toBe('n***')
        ->and(ClientContext::maskEmail(null))->toBeNull()
        ->and(ClientContext::fingerprint($one))->toBe(ClientContext::fingerprint($two))
        ->and(ClientContext::fingerprint($one))->not->toBe(ClientContext::fingerprint($other))
        ->and(ClientContext::fingerprint($one))->toMatch('/^[0-9a-f]{64}$/');
});

test('the offline geolocation resolves a configured range and falls back to unknown', function (): void {
    config(['siem.geoip.trust_headers' => false, 'siem.geoip.overrides' => [
        '203.0.113.0/24' => ['country' => 'ch', 'city' => 'Zurich', 'latitude' => 47.3769, 'longitude' => 8.5417],
        '198.51.100.7' => ['country' => 'JP', 'city' => 'Tokyo', 'latitude' => 35.6762, 'longitude' => 139.6503],
    ]]);
    $resolver = new ConfiguredGeoIpResolver;

    expect($resolver->resolve('203.0.113.77')->countryCode)->toBe('CH')
        ->and($resolver->resolve('203.0.113.77')->hasCoordinates())->toBeTrue()
        ->and($resolver->resolve('198.51.100.7')->city)->toBe('Tokyo')
        ->and($resolver->resolve('198.51.100.8')->countryCode)->toBeNull()
        ->and($resolver->resolve(null)->hasCoordinates())->toBeFalse();
});

test('the edge headers are trusted only when the setting is on', function (): void {
    $request = Request::create('/', 'GET', [], [], [], ['HTTP_CF_IPCOUNTRY' => 'DE', 'HTTP_X_GEO_CITY' => 'Berlin', 'HTTP_X_GEO_LATITUDE' => '52.52', 'HTTP_X_GEO_LONGITUDE' => '13.405']);
    $resolver = new ConfiguredGeoIpResolver;

    config(['siem.geoip.trust_headers' => false, 'siem.geoip.overrides' => []]);
    expect($resolver->resolve('192.0.2.1', $request)->countryCode)->toBeNull();

    config(['siem.geoip.trust_headers' => true]);
    $location = $resolver->resolve('192.0.2.1', $request);

    expect($location->countryCode)->toBe('DE')->and($location->city)->toBe('Berlin')->and($location->latitude)->toBe(52.52);
});
