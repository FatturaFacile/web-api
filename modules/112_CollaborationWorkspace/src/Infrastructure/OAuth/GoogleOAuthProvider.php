<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\OAuth;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;
use Modules\CollaborationWorkspace\Application\Contracts\OAuthProvider;
use Modules\CollaborationWorkspace\Application\Dto\OAuthResult;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Infrastructure\Security\InvalidJwtException;
use Modules\CollaborationWorkspace\Infrastructure\Security\JwtVerifier;

/**
 * Google Workspace (OpenID Connect, authorisation code flow with offline access). The hosted domain ("hd") of the verified id_token is the Workspace
 * domain of the company; a consumer account without hosted domain cannot connect a workspace.
 */
final class GoogleOAuthProvider implements OAuthProvider
{
    public function __construct(private readonly JwtVerifier $jwt) {}

    public function platform(): PlatformType
    {
        return PlatformType::GoogleWorkspace;
    }

    public function authorizeUrl(OAuthPurpose $purpose, string $state, string $nonce, string $redirectUri): string
    {
        $config = (array) config('collaboration_workspace.google');

        return $config['authorize_url'].'?'.http_build_query([
            'client_id' => $config['client_id'],
            'redirect_uri' => $redirectUri,
            'response_type' => 'code',
            'scope' => implode(' ', (array) $config['scopes']),
            'access_type' => 'offline',
            'prompt' => 'consent',
            'include_granted_scopes' => 'true',
            'state' => $state,
            'nonce' => $nonce,
        ]);
    }

    public function exchange(OAuthPurpose $purpose, string $code, string $redirectUri, string $nonce): OAuthResult
    {
        $config = (array) config('collaboration_workspace.google');

        try {
            $response = Http::asForm()->acceptJson()->timeout(15)->post((string) $config['token_url'], [
                'grant_type' => 'authorization_code',
                'code' => $code,
                'redirect_uri' => $redirectUri,
                'client_id' => $config['client_id'],
                'client_secret' => $config['client_secret'],
            ]);
        } catch (ConnectionException) {
            throw new ChatPlatformException('Google sign-in could not be reached.');
        }

        $idToken = $response->json('id_token');
        $accessToken = $response->json('access_token');

        if (! $response->successful() || ! is_string($idToken) || ! is_string($accessToken)) {
            throw new ChatPlatformException('Google refused the authorisation code.');
        }

        try {
            $claims = $this->jwt->verify(
                $idToken,
                (string) $config['jwks_uri'],
                [(string) $config['client_id']],
                static fn (string $issuer): bool => in_array($issuer, ['https://accounts.google.com', 'accounts.google.com'], true),
                $nonce,
            );
        } catch (InvalidJwtException $exception) {
            throw new ChatPlatformException('The Google id_token is not valid: '.$exception->getMessage());
        }

        $domain = isset($claims['hd']) ? strtolower((string) $claims['hd']) : '';

        if ($domain === '') {
            throw new ChatPlatformException('The Google account does not belong to a Workspace domain.');
        }

        return new OAuthResult(
            workspaceId: $domain,
            workspaceName: $domain,
            botUserId: null,
            externalUserId: (string) ($claims['sub'] ?? ''),
            externalEmail: isset($claims['email']) && ($claims['email_verified'] ?? false) ? (string) $claims['email'] : null,
            userTokens: $purpose === OAuthPurpose::Identity ? [
                'access_token' => $accessToken,
                'refresh_token' => (string) $response->json('refresh_token', ''),
                'expires_at' => now()->addSeconds((int) $response->json('expires_in', 3600))->toIso8601String(),
            ] : [],
        );
    }
}
