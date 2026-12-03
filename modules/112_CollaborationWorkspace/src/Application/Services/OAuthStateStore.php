<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Str;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * The anti CSRF state of an OAuth2 authorisation: an unguessable single use value bound to the company, the user, the platform and the purpose it
 * was issued for. A callback with a state of another company, user, platform or purpose, an expired state or a replayed one is refused.
 */
final class OAuthStateStore
{
    private const string Prefix = 'collaboration:oauth-state:';

    /**
     * @return array{state: string, nonce: string}
     */
    public function issue(string $tenantId, string $userId, PlatformType $platform, OAuthPurpose $purpose): array
    {
        $state = Str::random(48);
        $nonce = Str::random(32);

        Cache::put(self::Prefix.hash('sha256', $state), [
            'tenant_id' => $tenantId,
            'user_id' => $userId,
            'platform' => $platform->value,
            'purpose' => $purpose->value,
            'nonce' => $nonce,
        ], now()->addMinutes((int) config('collaboration_workspace.oauth.state_ttl_minutes', 10)));

        return ['state' => $state, 'nonce' => $nonce];
    }

    /**
     * Consumes the state: it is valid once. Returns the nonce bound to it, or null when anything does not match.
     */
    public function consume(string $state, string $tenantId, string $userId, PlatformType $platform, OAuthPurpose $purpose): ?string
    {
        $key = self::Prefix.hash('sha256', $state);

        /** @var array<string, string>|null $stored */
        $stored = Cache::pull($key);

        if (! is_array($stored)) {
            return null;
        }

        $matches = hash_equals($stored['tenant_id'] ?? '', $tenantId)
            && hash_equals($stored['user_id'] ?? '', $userId)
            && ($stored['platform'] ?? null) === $platform->value
            && ($stored['purpose'] ?? null) === $purpose->value;

        return $matches ? ($stored['nonce'] ?? null) : null;
    }
}
