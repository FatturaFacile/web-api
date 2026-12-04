<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaApiGroup;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Infrastructure\ArubaRateLimiter;
use Modules\ArubaEInvoicing\Infrastructure\ArubaTokenManager;

require_once __DIR__.'/ArubaSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    arubaSetUp($this);
    Cache::flush();
});

test('authentication is limited to one call per minute and IP: the second sign-in is refused before it leaves the server', function (): void {
    $configuration = arubaConfiguration($this, ['access_token' => null, 'access_token_expires_at' => null, 'refresh_token' => null, 'refresh_token_expires_at' => null]);
    arubaFake();
    $tokens = app(ArubaTokenManager::class);

    $tokens->signIn($configuration);

    expect(fn () => $tokens->signIn($configuration))->toThrow(ArubaApiException::class);
    Http::assertSentCount(1);

    try {
        $tokens->signIn($configuration);
    } catch (ArubaApiException $e) {
        expect($e->category)->toBe(ArubaApiException::RateLimited)->and($e->retryAfterSeconds)->toBeGreaterThan(0)->toBeLessThanOrEqual(60);
    }
});

test('concurrent callers share one login: a valid token is returned without any call', function (): void {
    $configuration = arubaConfiguration($this);
    Http::fake();

    $tokens = app(ArubaTokenManager::class);

    expect($tokens->accessToken($configuration))->toBe('token-1')->and($tokens->accessToken($configuration))->toBe('token-1');
    Http::assertNothingSent();
});

test('an expired access token is renewed with the refresh token, not with a new login', function (): void {
    $configuration = arubaConfiguration($this, ['access_token_expires_at' => now()->subMinute()]);
    arubaFake();

    expect(app(ArubaTokenManager::class)->accessToken($configuration))->toBe('token-new');

    Http::assertSent(fn ($request): bool => $request['grant_type'] === 'refresh_token' && $request['refresh_token'] === 'refresh-1');
    expect($configuration->refresh()->refresh_token)->toBe('refresh-new')->and($configuration->access_token_expires_at->isFuture())->toBeTrue();
});

test('a refresh token that Aruba refuses is dropped, and the fallback login still respects the one authentication per minute', function (): void {
    $configuration = arubaConfiguration($this, ['access_token_expires_at' => now()->subMinute()]);
    Http::fake([ARUBA_DEMO_AUTH.'/auth/signin' => Http::response(['error' => 'invalid_grant'], 400)]);

    try {
        app(ArubaTokenManager::class)->accessToken($configuration);
        $this->fail('The fallback login must wait for the next minute.');
    } catch (ArubaApiException $e) {
        expect($e->category)->toBe(ArubaApiException::RateLimited);
    }

    Http::assertSentCount(1);
    expect($configuration->refresh()->refresh_token)->toBeNull();

    // A minute later the login with the password goes through.
    Http::fake([ARUBA_DEMO_AUTH.'/auth/signin' => Http::response(['access_token' => 'token-login', 'expires_in' => 1800, 'refresh_token' => 'refresh-login'], 200)]);
    $this->travel(61)->seconds();

    expect(app(ArubaTokenManager::class)->accessToken($configuration))->toBe('token-login');
    Http::assertSent(fn ($request): bool => ($request['grant_type'] ?? null) === 'password');
});

test('uploads are limited to 30 per minute and IP for tier 0 and unlimited by IP above it', function (): void {
    $tier0 = arubaConfiguration($this, ['tier' => 0, 'hourly_limit' => 1000]);
    $limiter = app(ArubaRateLimiter::class);

    for ($i = 0; $i < 30; $i++) {
        $limiter->hit($tier0, ArubaApiGroup::Upload);
    }

    expect(fn () => $limiter->hit($tier0, ArubaApiGroup::Upload))->toThrow(ArubaApiException::class);

    $tier0->forceFill(['tier' => 1])->save();
    $limiter->hit($tier0->refresh(), ArubaApiGroup::Upload);
    expect(true)->toBeTrue();
});

test('searches are limited to 12 per minute and IP', function (): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 1000]);
    $limiter = app(ArubaRateLimiter::class);

    for ($i = 0; $i < 12; $i++) {
        $limiter->hit($configuration, ArubaApiGroup::Search);
    }

    expect(fn () => $limiter->hit($configuration, ArubaApiGroup::Search))->toThrow(ArubaApiException::class);
});

test('the hourly quota of the tier is a leaky bucket that reports how long to wait', function (): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 3]);
    $limiter = app(ArubaRateLimiter::class);

    $limiter->hit($configuration, ArubaApiGroup::Other);
    $limiter->hit($configuration, ArubaApiGroup::Other);
    $limiter->hit($configuration, ArubaApiGroup::Other);

    expect($limiter->usage($configuration))->toMatchArray(['used' => 3, 'limit' => 3, 'remaining' => 0]);

    try {
        $limiter->hit($configuration, ArubaApiGroup::Other);
        $this->fail('The fourth call must be refused.');
    } catch (ArubaApiException $e) {
        expect($e->isRetryable())->toBeTrue()->and($e->retryAfterSeconds)->toBeGreaterThan(0)->toBeLessThanOrEqual(3600);
    }

    $this->travel(61)->minutes();
    $limiter->hit($configuration, ArubaApiGroup::Other);
    expect($limiter->usage($configuration)['used'])->toBe(1);
});

test('the authentication calls do not use the hourly quota', function (): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 1]);

    app(ArubaRateLimiter::class)->hit($configuration, ArubaApiGroup::Auth);

    expect(app(ArubaRateLimiter::class)->usage($configuration)['used'])->toBe(0);
});

test('an HTTP 429 of Aruba puts the group in cool-down for the time it asked', function (): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 1000]);
    Http::fake([ARUBA_DEMO_WS.'/api/v2/invoices-out*' => Http::response('slow down', 429, ['Retry-After' => '120'])]);
    $client = app(ArubaClient::class);

    try {
        $client->findInvoices($configuration, 'out', ['creationStartDate' => '2027-01-19T00:00:00Z', 'creationEndDate' => '2027-01-20T00:00:00Z']);
        $this->fail('Aruba answered 429.');
    } catch (ArubaApiException $e) {
        expect($e->category)->toBe(ArubaApiException::RateLimited)->and($e->retryAfterSeconds)->toBe(120);
    }

    Http::assertSentCount(1);

    // The second call does not even leave the server.
    expect(fn () => $client->findInvoices($configuration, 'out', []))->toThrow(ArubaApiException::class);
    Http::assertSentCount(1);
});

test('HTTP errors are mapped to the category the callers decide on', function (int $status, string $category, bool $retryable): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 1000]);
    Http::fake([ARUBA_DEMO_AUTH.'/auth/userInfo' => Http::response(['message' => 'x'], $status)]);

    try {
        app(ArubaClient::class)->userInfo($configuration);
        $this->fail('The call must fail.');
    } catch (ArubaApiException $e) {
        expect($e->category)->toBe($category)->and($e->isRetryable())->toBe($retryable)->and($e->httpStatus)->toBe($status);
    }
})->with([
    'bad request' => [400, ArubaApiException::BadRequest, false],
    'forbidden' => [403, ArubaApiException::Forbidden, false],
    'not found' => [404, ArubaApiException::NotFound, false],
    'too large' => [413, ArubaApiException::TooLarge, false],
    'server error' => [500, ArubaApiException::Server, true],
]);

test('an HTTP 401 renews the token once and repeats the call', function (): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 1000]);
    Http::fake([
        ARUBA_DEMO_AUTH.'/auth/userInfo' => Http::sequence([Http::response('expired', 401), Http::response(['userDescription' => 'Rossi Srl'], 200)]),
        ARUBA_DEMO_AUTH.'/auth/signin' => Http::response(['access_token' => 'token-fresh', 'expires_in' => 1800, 'refresh_token' => 'refresh-fresh'], 200),
    ]);

    expect(app(ArubaClient::class)->userInfo($configuration))->toMatchArray(['userDescription' => 'Rossi Srl']);
});

test('a disabled integration never calls Aruba', function (): void {
    $configuration = arubaConfiguration($this, ['enabled' => false]);
    Http::fake();

    expect(fn () => app(ArubaClient::class)->userInfo($configuration))->toThrow(ArubaApiException::class);
    Http::assertNothingSent();
});

test('a file over 5 MB is refused before any call', function (): void {
    $configuration = arubaConfiguration($this);
    Http::fake();

    try {
        app(ArubaClient::class)->upload($configuration, str_repeat('x', 5 * 1024 * 1024 + 1));
        $this->fail('The file is too large.');
    } catch (ArubaApiException $e) {
        expect($e->category)->toBe(ArubaApiException::TooLarge)->and($e->httpStatus)->toBe(413);
    }

    Http::assertNothingSent();
});

test('the API answers a limit with 429 and the Retry-After header', function (): void {
    $configuration = arubaConfiguration($this, ['hourly_limit' => 1]);
    app(ArubaRateLimiter::class)->hit($configuration, ArubaApiGroup::Other);
    Http::fake();

    $this->postJson(ARUBA_SETTINGS.'/multicedenti/report')
        ->assertStatus(429)
        ->assertHeader('Retry-After')
        ->assertJsonPath('type', 'aruba:rate_limited');
    Http::assertNothingSent();
});
