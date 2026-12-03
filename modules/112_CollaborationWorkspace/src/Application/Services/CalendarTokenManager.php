<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;

/**
 * The delegated access token of a linked user for the calendar APIs: the stored one while it is valid, otherwise a new one obtained with the refresh token
 * (Microsoft Entra ID or Google), stored encrypted again. A refresh the provider refuses means the user revoked the consent: the calendar needs relinking.
 */
final class CalendarTokenManager
{
    private const int ExpirySkewSeconds = 120;

    public function accessToken(CollaborationUserIdentity $identity): string
    {
        $token = $identity->token('access_token');
        $expiresAt = $identity->token('expires_at');

        if ($token !== null && $expiresAt !== null && now()->addSeconds(self::ExpirySkewSeconds)->lessThan($expiresAt)) {
            return $token;
        }

        $refresh = $identity->token('refresh_token');

        if ($refresh === null) {
            throw new ChatPlatformException('The calendar access expired and cannot be renewed: the account must be linked again.');
        }

        [$url, $form] = match ($identity->platform_type) {
            PlatformType::MicrosoftTeamsEntraGraph => [
                rtrim((string) config('collaboration_workspace.teams.login_base_url'), '/').'/organizations/oauth2/v2.0/token',
                ['client_id' => config('collaboration_workspace.teams.client_id'), 'client_secret' => config('collaboration_workspace.teams.client_secret'), 'scope' => implode(' ', (array) config('collaboration_workspace.teams.identity_scopes'))],
            ],
            PlatformType::GoogleWorkspace => [
                (string) config('collaboration_workspace.google.token_url'),
                ['client_id' => config('collaboration_workspace.google.client_id'), 'client_secret' => config('collaboration_workspace.google.client_secret')],
            ],
            PlatformType::SlackApp => throw new ChatPlatformException('Slack has no calendar.'),
        };

        try {
            $response = Http::asForm()->acceptJson()->timeout(15)->post($url, $form + ['grant_type' => 'refresh_token', 'refresh_token' => $refresh]);
        } catch (ConnectionException) {
            throw new ChatPlatformException('The sign-in service could not be reached.');
        }

        $access = $response->json('access_token');

        if (! $response->successful() || ! is_string($access) || $access === '') {
            throw new ChatPlatformException('The provider refused to renew the calendar access: the account must be linked again.');
        }

        $identity->encrypted_oauth_tokens_json = [
            'access_token' => $access,
            'refresh_token' => (string) ($response->json('refresh_token') ?: $refresh),
            'expires_at' => now()->addSeconds((int) $response->json('expires_in', 3600))->toIso8601String(),
        ];
        $identity->save();

        return $access;
    }
}
