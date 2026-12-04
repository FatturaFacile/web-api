<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Mobile\PkceAuthorizationService;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Str;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * OAuth 2.0 account linking for the voice platforms: Authorization Code Grant with PKCE (S256) and refresh tokens, as Alexa and Google Assistant
 * expect it. The signed-in user approves in the web app (authorize), the platform exchanges the single-use code at the token endpoint. The tokens are
 * opaque, stored as hashes on the linking and accepted by the voice endpoints only: they never open the rest of the API.
 */
final class VoiceOAuthService
{
    public function __construct(
        private readonly VoiceLinkingService $linkings,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{client_id: string, client_secret: ?string, redirect_uris: list<string>, platform: string, key: string}|null
     */
    public function client(string $clientId): ?array
    {
        /** @var array<string, array<string, mixed>> $clients */
        $clients = (array) config('voice_assistant.oauth.clients', []);

        foreach ($clients as $key => $client) {
            if (hash_equals((string) ($client['client_id'] ?? ''), $clientId) && $clientId !== '') {
                return [
                    'client_id' => (string) $client['client_id'],
                    'client_secret' => isset($client['client_secret']) && $client['client_secret'] !== '' ? (string) $client['client_secret'] : null,
                    'redirect_uris' => array_values(array_map('strval', (array) ($client['redirect_uris'] ?? []))),
                    'platform' => (string) $client['platform'],
                    'key' => (string) $key,
                ];
            }
        }

        return null;
    }

    /**
     * The user approves the link (step 1). Returns the URL the browser goes back to, with the single-use code and the state of the platform.
     *
     * @return array{redirect_to: string, code: string, expires_in: int}|null null when the client or the redirect URI is not registered
     */
    public function authorize(User $user, string $tenantId, string $clientId, string $redirectUri, ?string $state, ?string $codeChallenge, string $locale): ?array
    {
        $client = $this->client($clientId);

        if ($client === null || ! in_array($redirectUri, $client['redirect_uris'], true)) {
            return null;
        }

        // A public client (no secret: the phone apps) must prove possession with PKCE; a confidential one may skip it.
        if ($client['client_secret'] === null && ($codeChallenge === null || $codeChallenge === '')) {
            return null;
        }

        $code = Str::random(64);
        $ttl = (int) config('voice_assistant.oauth.code_ttl_seconds', 120);

        Cache::put($this->codeKey($code), [
            'user_id' => $user->id,
            'tenant_id' => $tenantId,
            'client_id' => $client['client_id'],
            'redirect_uri' => $redirectUri,
            'challenge' => $codeChallenge,
            'locale' => $locale,
        ], now()->addSeconds($ttl));

        $separator = str_contains($redirectUri, '?') ? '&' : '?';
        $query = http_build_query(array_filter(['code' => $code, 'state' => $state], static fn (?string $value): bool => $value !== null && $value !== ''));

        return ['redirect_to' => $redirectUri.$separator.$query, 'code' => $code, 'expires_in' => $ttl];
    }

    /**
     * Step 2: the platform trades the code for tokens. Returns null for any invalid grant (unknown client, wrong secret, used or expired code,
     * mismatching redirect URI or PKCE verifier) so the controller answers the standard invalid_grant error.
     *
     * @return array{access_token: string, refresh_token: string, token_type: string, expires_in: int, tenant_id: string, linking_id: string}|null
     */
    public function exchangeCode(string $clientId, ?string $clientSecret, string $code, string $redirectUri, ?string $codeVerifier): ?array
    {
        $client = $this->client($clientId);

        if ($client === null || ! $this->secretMatches($client, $clientSecret)) {
            return null;
        }

        $grant = Cache::pull($this->codeKey($code)); // single use even on failure

        if (! is_array($grant) || $grant['client_id'] !== $client['client_id'] || $grant['redirect_uri'] !== $redirectUri) {
            return null;
        }

        if (($grant['challenge'] ?? null) !== null && $grant['challenge'] !== '') {
            if ($codeVerifier === null || ! hash_equals((string) $grant['challenge'], PkceAuthorizationService::challengeFor($codeVerifier))) {
                return null;
            }
        }

        $user = User::query()->find($grant['user_id']);
        $tenant = Tenant::query()->find($grant['tenant_id']);

        if (! $user instanceof User || ! $user->is_active || ! $tenant instanceof Tenant) {
            return null;
        }

        return $this->tenantContext->runWithTenant($tenant, function () use ($user, $tenant, $client, $grant): array {
            $linking = $this->linkings->link(
                $user,
                (string) $tenant->id,
                VoicePlatform::from($client['platform']),
                VoiceLocale::fromPlatformTag((string) $grant['locale']),
                ['oauth_client_id' => $client['client_id'], 'external_account_id' => (string) $user->id.':'.$client['key']],
            );

            return $this->issueTokens($linking);
        });
    }

    /**
     * Refresh grant: a new access token and a rotated refresh token for the same link.
     *
     * @return array{access_token: string, refresh_token: string, token_type: string, expires_in: int, tenant_id: string, linking_id: string}|null
     */
    public function refresh(string $clientId, ?string $clientSecret, string $refreshToken): ?array
    {
        $client = $this->client($clientId);

        if ($client === null || ! $this->secretMatches($client, $clientSecret) || ! str_starts_with($refreshToken, VoiceLinkingService::TOKEN_PREFIX)) {
            return null;
        }

        $linking = VoiceAssistantAccountLinking::query()
            ->withoutGlobalScope(TenantScope::class)
            ->where('refresh_token_hash', hash('sha256', $refreshToken))
            ->where('oauth_client_id', $client['client_id'])
            ->where('is_active', true)
            ->first();

        if ($linking === null || ($linking->refresh_token_expires_at !== null && $linking->refresh_token_expires_at->isPast())) {
            return null;
        }

        return $this->issueTokens($linking);
    }

    /**
     * @return array{access_token: string, refresh_token: string, token_type: string, expires_in: int, tenant_id: string, linking_id: string}
     */
    public function issueTokens(VoiceAssistantAccountLinking $linking): array
    {
        $access = VoiceLinkingService::TOKEN_PREFIX.Str::random(48);
        $refresh = VoiceLinkingService::TOKEN_PREFIX.Str::random(64);
        $ttl = (int) config('voice_assistant.oauth.access_ttl_seconds', 3600);

        $linking->forceFill([
            'access_token_hash' => hash('sha256', $access),
            'access_token_expires_at' => now()->addSeconds($ttl),
            'refresh_token_hash' => hash('sha256', $refresh),
            'refresh_token_expires_at' => now()->addDays((int) config('voice_assistant.oauth.token_ttl_days', 90)),
        ])->saveQuietly();

        return [
            'access_token' => $access,
            'refresh_token' => $refresh,
            'token_type' => 'Bearer',
            'expires_in' => $ttl,
            'tenant_id' => (string) $linking->tenant_id,
            'linking_id' => $linking->id,
        ];
    }

    /**
     * What an administrator needs to configure the platform console: the endpoints, the client and the allowed redirect URIs of each client.
     *
     * @return list<array{platform: string, client_id: string, redirect_uris: list<string>, authorization_url: string, token_url: string, scopes: list<string>, pkce: string}>
     */
    public function setupInstructions(string $webBaseUrl, string $apiBaseUrl): array
    {
        $rows = [];

        foreach ((array) config('voice_assistant.oauth.clients', []) as $key => $client) {
            $resolved = $this->client((string) ($client['client_id'] ?? ''));

            if ($resolved === null) {
                continue;
            }

            $rows[] = [
                'platform' => $resolved['platform'],
                'client_id' => $resolved['client_id'],
                'redirect_uris' => $resolved['redirect_uris'],
                'authorization_url' => rtrim($webBaseUrl, '/').'/voice-assistant/link?client='.$key,
                'token_url' => rtrim($apiBaseUrl, '/').'/api/v1/voice/oauth/token',
                'scopes' => ['voice'],
                'pkce' => 'S256',
            ];
        }

        return $rows;
    }

    /**
     * @param  array{client_secret: ?string}  $client
     */
    private function secretMatches(array $client, ?string $secret): bool
    {
        if ($client['client_secret'] === null) {
            return true; // public client: PKCE is the proof
        }

        return $secret !== null && hash_equals($client['client_secret'], $secret);
    }

    private function codeKey(string $code): string
    {
        return 'voice:oauth:code:'.hash('sha256', $code);
    }
}
