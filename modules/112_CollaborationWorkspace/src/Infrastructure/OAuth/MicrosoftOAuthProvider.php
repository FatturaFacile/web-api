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
 * Microsoft Entra ID (OpenID Connect, authorisation code flow, multi tenant "organizations" endpoint). The directory (tid) of the id_token is the Teams
 * tenant of the company; the object id (oid) is the person. Tokens of the administrator who connects the workspace are not kept: only the delegated
 * tokens of a user who links a calendar are.
 */
final class MicrosoftOAuthProvider implements OAuthProvider
{
    public function __construct(private readonly JwtVerifier $jwt) {}

    public function platform(): PlatformType
    {
        return PlatformType::MicrosoftTeamsEntraGraph;
    }

    public function authorizeUrl(OAuthPurpose $purpose, string $state, string $nonce, string $redirectUri): string
    {
        $config = (array) config('collaboration_workspace.teams');
        $scopes = $purpose === OAuthPurpose::Workspace ? $config['connect_scopes'] : $config['identity_scopes'];

        return rtrim((string) $config['login_base_url'], '/').'/organizations/oauth2/v2.0/authorize?'.http_build_query([
            'client_id' => $config['client_id'],
            'response_type' => 'code',
            'redirect_uri' => $redirectUri,
            'response_mode' => 'query',
            'scope' => implode(' ', (array) $scopes),
            'state' => $state,
            'nonce' => $nonce,
            'prompt' => $purpose === OAuthPurpose::Workspace ? 'consent' : 'select_account',
        ]);
    }

    public function exchange(OAuthPurpose $purpose, string $code, string $redirectUri, string $nonce): OAuthResult
    {
        $config = (array) config('collaboration_workspace.teams');
        $login = rtrim((string) $config['login_base_url'], '/');
        $scopes = $purpose === OAuthPurpose::Workspace ? $config['connect_scopes'] : $config['identity_scopes'];

        try {
            $response = Http::asForm()->acceptJson()->timeout(15)->post($login.'/organizations/oauth2/v2.0/token', [
                'grant_type' => 'authorization_code',
                'code' => $code,
                'redirect_uri' => $redirectUri,
                'client_id' => $config['client_id'],
                'client_secret' => $config['client_secret'],
                'scope' => implode(' ', (array) $scopes),
            ]);
        } catch (ConnectionException) {
            throw new ChatPlatformException('Microsoft sign-in could not be reached.');
        }

        $idToken = $response->json('id_token');
        $accessToken = $response->json('access_token');

        if (! $response->successful() || ! is_string($idToken) || ! is_string($accessToken)) {
            throw new ChatPlatformException('Microsoft refused the authorisation code.');
        }

        try {
            $claims = $this->jwt->verify(
                $idToken,
                $login.'/common/discovery/v2.0/keys',
                [(string) $config['client_id']],
                static fn (string $issuer): bool => preg_match('#^'.preg_quote($login, '#').'/[0-9a-fA-F-]{36}/v2\.0$#', $issuer) === 1,
                $nonce,
            );
        } catch (InvalidJwtException $exception) {
            throw new ChatPlatformException('The Microsoft id_token is not valid: '.$exception->getMessage());
        }

        $directory = (string) ($claims['tid'] ?? '');

        if ($directory === '' || ! isset($claims['oid'])) {
            throw new ChatPlatformException('The Microsoft id_token carries no directory or user.');
        }

        $email = $claims['email'] ?? $claims['preferred_username'] ?? $claims['upn'] ?? null;
        $userTokens = $purpose === OAuthPurpose::Identity ? [
            'access_token' => $accessToken,
            'refresh_token' => (string) $response->json('refresh_token', ''),
            'expires_at' => now()->addSeconds((int) $response->json('expires_in', 3600))->toIso8601String(),
        ] : [];

        return new OAuthResult(
            workspaceId: $directory,
            workspaceName: $purpose === OAuthPurpose::Workspace ? $this->organizationName($accessToken) : null,
            botUserId: null,
            externalUserId: (string) $claims['oid'],
            externalEmail: is_string($email) ? $email : null,
            workspaceTokens: $purpose === OAuthPurpose::Workspace ? ['service_url' => 'https://smba.trafficmanager.net/teams/'] : [],
            userTokens: $userTokens,
        );
    }

    private function organizationName(string $accessToken): ?string
    {
        try {
            $name = Http::withToken($accessToken)->acceptJson()->timeout(10)
                ->get(rtrim((string) config('collaboration_workspace.teams.graph_base_url'), '/').'/organization', ['$select' => 'displayName'])
                ->json('value.0.displayName');
        } catch (ConnectionException) {
            return null;
        }

        return is_string($name) ? $name : null;
    }
}
