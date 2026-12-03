<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Security;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;

/**
 * Authenticates a call of the Bot Framework (Microsoft Teams) to the bot endpoint: the "Authorization: Bearer" JWT must be signed by a key of the
 * OpenID metadata document of the Bot Framework, be issued by https://api.botframework.com for the application id of the bot, and not be expired.
 * When the token carries a "serviceurl" claim it must be the service URL of the activity, so a valid token cannot be replayed with another reply address.
 */
final class BotFrameworkTokenVerifier
{
    public function __construct(private readonly JwtVerifier $jwt) {}

    /**
     * @return array<string, mixed> the claims of the token
     *
     * @throws InvalidJwtException
     */
    public function verify(?string $authorizationHeader, ?string $activityServiceUrl = null): array
    {
        $appId = (string) config('collaboration_workspace.teams.bot_app_id', '');

        if ($appId === '') {
            throw new InvalidJwtException('The Teams bot is not configured.');
        }

        if ($authorizationHeader === null || ! str_starts_with($authorizationHeader, 'Bearer ')) {
            throw new InvalidJwtException('No bearer token.');
        }

        $issuer = (string) config('collaboration_workspace.teams.bot_issuer', 'https://api.botframework.com');

        $claims = $this->jwt->verify(
            trim(substr($authorizationHeader, 7)),
            $this->jwksUri(),
            [$appId],
            static fn (string $value): bool => $value === $issuer,
            null,
            (int) config('collaboration_workspace.teams.jwt_leeway_seconds', 300),
        );

        $tokenServiceUrl = $claims['serviceurl'] ?? $claims['serviceUrl'] ?? null;

        if (is_string($tokenServiceUrl) && $activityServiceUrl !== null && rtrim($tokenServiceUrl, '/') !== rtrim($activityServiceUrl, '/')) {
            throw new InvalidJwtException('The service URL of the activity does not match the token.');
        }

        return $claims;
    }

    /**
     * The key set location listed by the OpenID metadata document of the Bot Framework.
     *
     * @throws InvalidJwtException
     */
    private function jwksUri(): string
    {
        $metadataUrl = (string) config('collaboration_workspace.teams.bot_openid_metadata_url');
        $cacheKey = 'collaboration:bot-openid:'.hash('sha256', $metadataUrl);
        $cached = Cache::get($cacheKey);

        if (is_string($cached) && $cached !== '') {
            return $cached;
        }

        $uri = Http::acceptJson()->timeout(10)->get($metadataUrl)->json('jwks_uri');

        if (! is_string($uri) || $uri === '') {
            throw new InvalidJwtException('The OpenID metadata of the Bot Framework is not available.');
        }

        Cache::put($cacheKey, $uri, 86400);

        return $uri;
    }
}
