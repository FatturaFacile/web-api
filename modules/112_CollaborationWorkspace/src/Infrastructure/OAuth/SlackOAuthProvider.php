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
 * Slack: the workspace is installed with the v2 OAuth flow (bot token, bot user, team), a person is identified with "Sign in with Slack" (OpenID Connect).
 */
final class SlackOAuthProvider implements OAuthProvider
{
    public function __construct(private readonly JwtVerifier $jwt) {}

    public function platform(): PlatformType
    {
        return PlatformType::SlackApp;
    }

    public function authorizeUrl(OAuthPurpose $purpose, string $state, string $nonce, string $redirectUri): string
    {
        $config = (array) config('collaboration_workspace.slack');

        if ($purpose === OAuthPurpose::Workspace) {
            return $config['authorize_url'].'?'.http_build_query([
                'client_id' => $config['client_id'],
                'scope' => implode(',', (array) $config['bot_scopes']),
                'redirect_uri' => $redirectUri,
                'state' => $state,
            ]);
        }

        return $config['openid_authorize_url'].'?'.http_build_query([
            'response_type' => 'code',
            'client_id' => $config['client_id'],
            'scope' => implode(' ', (array) $config['identity_scopes']),
            'redirect_uri' => $redirectUri,
            'state' => $state,
            'nonce' => $nonce,
        ]);
    }

    public function exchange(OAuthPurpose $purpose, string $code, string $redirectUri, string $nonce): OAuthResult
    {
        $config = (array) config('collaboration_workspace.slack');
        $form = ['client_id' => $config['client_id'], 'client_secret' => $config['client_secret'], 'code' => $code, 'redirect_uri' => $redirectUri];

        try {
            if ($purpose === OAuthPurpose::Workspace) {
                $response = Http::asForm()->acceptJson()->timeout(15)->post(rtrim((string) $config['api_base_url'], '/').'/oauth.v2.access', $form);
                $body = (array) $response->json();

                if (($body['ok'] ?? false) !== true || ! isset($body['access_token'], $body['team']['id'])) {
                    throw new ChatPlatformException('Slack refused the authorisation code: '.(string) ($body['error'] ?? 'http_'.$response->status()));
                }

                return new OAuthResult(
                    workspaceId: (string) $body['team']['id'],
                    workspaceName: isset($body['team']['name']) ? (string) $body['team']['name'] : null,
                    botUserId: isset($body['bot_user_id']) ? (string) $body['bot_user_id'] : null,
                    externalUserId: isset($body['authed_user']['id']) ? (string) $body['authed_user']['id'] : null,
                    externalEmail: null,
                    workspaceTokens: ['bot_access_token' => (string) $body['access_token'], 'bot_scopes' => (string) ($body['scope'] ?? '')],
                );
            }

            $response = Http::asForm()->acceptJson()->timeout(15)->post((string) $config['openid_token_url'], $form + ['grant_type' => 'authorization_code']);
            $idToken = $response->json('id_token');

            if (! is_string($idToken) || $idToken === '') {
                throw new ChatPlatformException('Slack returned no id_token.');
            }
        } catch (ConnectionException) {
            throw new ChatPlatformException('Slack could not be reached.');
        }

        try {
            $claims = $this->jwt->verify($idToken, (string) $config['jwks_uri'], [(string) $config['client_id']], static fn (string $issuer): bool => $issuer === 'https://slack.com', $nonce);
        } catch (InvalidJwtException $exception) {
            throw new ChatPlatformException('The Slack id_token is not valid: '.$exception->getMessage());
        }

        return new OAuthResult(
            workspaceId: (string) ($claims['https://slack.com/team_id'] ?? ''),
            workspaceName: isset($claims['https://slack.com/team_name']) ? (string) $claims['https://slack.com/team_name'] : null,
            botUserId: null,
            externalUserId: (string) ($claims['https://slack.com/user_id'] ?? $claims['sub'] ?? ''),
            externalEmail: isset($claims['email']) ? (string) $claims['email'] : null,
        );
    }
}
