<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\CollaborationWorkspace\Application\Commands\ConnectCollaborationWorkspaceCommand;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Application\Exceptions\CollaborationException;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Application\Services\OAuthStateStore;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * Finishes the OAuth2 connection of a workspace: the state must be the one issued to this administrator for this company and platform (single use), the
 * code is exchanged, and the workspace the provider vouches for becomes the one active integration of the platform for the company.
 */
final class ConnectCollaborationWorkspaceHandler
{
    public function __construct(
        private readonly ChatPlatforms $platforms,
        private readonly OAuthStateStore $states,
    ) {}

    public function handle(ConnectCollaborationWorkspaceCommand $command): CollaborationWorkspaceIntegration
    {
        $nonce = $this->states->consume($command->state, $command->tenantId, $command->userId, $command->platform, OAuthPurpose::Workspace);

        if ($nonce === null) {
            throw CollaborationException::because('invalid_state', 'COLLAB_WS.ERR.INVALID_STATE', 422);
        }

        try {
            $result = $this->platforms->oauth($command->platform)->exchange(OAuthPurpose::Workspace, $command->code, (string) config('collaboration_workspace.oauth.redirect_uri'), $nonce);
        } catch (ChatPlatformException $exception) {
            report($exception);

            throw CollaborationException::because('oauth_failed', 'COLLAB_WS.ERR.OAUTH_FAILED', 422);
        }

        /** @var CollaborationWorkspaceIntegration $integration */
        $integration = DB::transaction(function () use ($command, $result): CollaborationWorkspaceIntegration {
            $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', $command->platform->value)->first() ?? new CollaborationWorkspaceIntegration;
            $changedWorkspace = $integration->exists && $integration->external_tenant_or_workspace_id !== $result->workspaceId;

            $integration->fill([
                'tenant_id' => $command->tenantId,
                'platform_type' => $command->platform,
                'external_tenant_or_workspace_id' => $result->workspaceId,
                'external_workspace_name' => $result->workspaceName,
                'bot_user_id' => $result->botUserId ?? ($changedWorkspace ? null : $integration->bot_user_id),
                'default_alerts_channel_id' => $changedWorkspace ? null : $integration->default_alerts_channel_id,
                'is_active' => true,
                'connected_by_user_id' => $command->userId,
            ]);
            $integration->encrypted_oauth_tokens_json = $result->workspaceTokens + ($changedWorkspace ? [] : ($integration->encrypted_oauth_tokens_json ?? []));
            $integration->save();

            return $integration;
        });

        $this->checkHealth($integration);

        return $integration->refresh();
    }

    private function checkHealth(CollaborationWorkspaceIntegration $integration): void
    {
        $health = $integration->platform_type->isChat() ? $this->platforms->client($integration->platform_type)->health($integration) : ['ok' => true, 'error' => null];

        $integration->forceFill([
            'last_health_check_at' => now(),
            'last_health_status' => $health['ok'] ? 'healthy' : 'failing',
            'last_health_error' => $health['error'],
        ])->save();
    }
}
