<?php

declare(strict_types=1);

use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\Http;
use Modules\PluginMarketplace\Application\Services\SandboxedHttpClient;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;

function plgHttp(bool $scope = true, int $remaining = 5000): SandboxedHttpClient
{
    return new SandboxedHttpClient(['api.example.com', 'Pay.Example.org'], $scope, static fn (): int => $remaining);
}

function plgBlockedBecause(string $url, string $method = 'GET', ?SandboxedHttpClient $client = null): string
{
    try {
        ($client ?? plgHttp())->request($method, $url);

        return 'allowed';
    } catch (PluginSandboxViolation $violation) {
        return $violation->violation();
    }
}

test('a request to a declared HTTPS host goes through', function (): void {
    Http::fake(['https://api.example.com/*' => Http::response(['ok' => true], 200, ['X-Trace' => 'abc'])]);

    $response = plgHttp()->request('POST', 'https://api.example.com/v1/invoices?draft=1', ['json' => ['number' => 'F-1'], 'headers' => ['X-Api-Key' => 'k']]);

    expect($response['status'])->toBe(200)
        ->and(json_decode($response['body'], true))->toBe(['ok' => true])
        ->and($response['headers']['x-trace'])->toBe('abc');

    Http::assertSent(fn (Request $request): bool => $request->method() === 'POST'
        && $request->url() === 'https://api.example.com/v1/invoices?draft=1'
        && $request->hasHeader('X-Api-Key', 'k'));
});

test('the host match is case insensitive and exact', function (): void {
    Http::fake(['*' => Http::response('', 204)]);

    expect(plgHttp()->request('GET', 'https://PAY.example.org/status')['status'])->toBe(204)
        ->and(plgBlockedBecause('https://evil.api.example.com/'))->toBe('http_domain_blocked')
        ->and(plgBlockedBecause('https://api.example.com.evil.net/'))->toBe('http_domain_blocked')
        ->and(plgBlockedBecause('https://example.com/'))->toBe('http_domain_blocked');
});

test('undeclared domains are blocked before anything is sent', function (): void {
    Http::fake();

    foreach (['https://evil.example.net/steal', 'https://169.254.169.254/latest/meta-data', 'https://[::1]/', 'https://127.0.0.1/'] as $url) {
        expect(plgBlockedBecause($url))->toBe('http_domain_blocked', $url);
    }

    Http::assertNothingSent();
});

test('only HTTPS on the default port without credentials is allowed', function (): void {
    Http::fake();

    expect(plgBlockedBecause('http://api.example.com/'))->toBe('http_not_https')
        ->and(plgBlockedBecause('ftp://api.example.com/'))->toBe('http_not_https')
        ->and(plgBlockedBecause('https://api.example.com:8443/'))->toBe('http_port_forbidden')
        ->and(plgBlockedBecause('https://user:pass@api.example.com/'))->toBe('http_url_credentials')
        ->and(plgBlockedBecause('https://api.example.com@evil.example.net/'))->toBe('http_url_credentials')
        ->and(plgBlockedBecause('not a url'))->toBe('http_url_invalid')
        ->and(plgBlockedBecause('//api.example.com/'))->toBe('http_url_invalid');

    Http::assertNothingSent();
});

test('the plugin needs the outbound scope and a known method', function (): void {
    Http::fake();

    expect(plgBlockedBecause('https://api.example.com/', 'GET', plgHttp(scope: false)))->toBe('http_scope_missing')
        ->and(plgBlockedBecause('https://api.example.com/', 'TRACE'))->toBe('http_method_forbidden')
        ->and(plgBlockedBecause('https://api.example.com/', 'CONNECT'))->toBe('http_method_forbidden');

    Http::assertNothingSent();
});

test('a spent time budget stops the request', function (): void {
    Http::fake();

    expect(plgBlockedBecause('https://api.example.com/', 'GET', plgHttp(remaining: 0)))->toBe('timeout');

    Http::assertNothingSent();
});

test('redirects are not followed', function (): void {
    Http::fake(['https://api.example.com/*' => Http::response('', 302, ['Location' => 'https://evil.example.net/'])]);

    $response = plgHttp()->request('GET', 'https://api.example.com/redirect');

    expect($response['status'])->toBe(302)->and($response['headers']['location'])->toBe('https://evil.example.net/');

    Http::assertSentCount(1);
});
