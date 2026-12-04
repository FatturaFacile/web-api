<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\CollaborationWorkspace\Application\Commands\LinkCollaborationIdentityCommand;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Application\Exceptions\CollaborationException;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Application\Services\OAuthStateStore;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * Links the personal account of a user: the OpenID Connect result must come from the workspace the company connected, and an external account belongs to
 * one user of the company only. Only a verified identity can decide a card, preview a record or ask the Copilot from the chat.
 */
final class LinkCollaborationIdentityHandler
{
    public function __construct(
        private readonly ChatPlatforms $platforms,
        private readonly OAuthStateStore $states,
    ) {}

    public function handle(LinkCollaborationIdentityCommand $command): CollaborationUserIdentity
    {
        $nonce = $this->states->consume($command->state, $command->tenantId, $command->userId, $command->platform, OAuthPurpose::Identity);

        if ($nonce === null) {
            throw CollaborationException::because('invalid_state', 'COLLAB_WS.ERR.INVALID_STATE', 422);
        }

        $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', $command->platform->value)->where('is_active', true)->first();

        if ($integration === null) {
            throw CollaborationException::because('workspace_not_connected', 'COLLAB_WS.ERR.WORKSPACE_NOT_CONNECTED', 409);
        }

        try {
            $result = $this->platforms->oauth($command->platform)->exchange(OAuthPurpose::Identity, $command->code, (string) config('collaboration_workspace.oauth.redirect_uri'), $nonce);
        } catch (ChatPlatformException $exception) {
            report($exception);

            throw CollaborationException::because('oauth_failed', 'COLLAB_WS.ERR.OAUTH_FAILED', 422);
        }

        if ($result->externalUserId === null || $result->externalUserId === '' || strcasecmp($result->workspaceId, $integration->external_tenant_or_workspace_id) !== 0) {
            throw CollaborationException::because('workspace_mismatch', 'COLLAB_WS.ERR.WORKSPACE_MISMATCH', 403);
        }

        $taken = CollaborationUserIdentity::query()
            ->where('platform_type', $command->platform->value)
            ->where('external_user_id', $result->externalUserId)
            ->where('user_id', '!=', $command->userId)
            ->exists();

        if ($taken) {
            throw CollaborationException::because('identity_in_use', 'COLLAB_WS.ERR.IDENTITY_IN_USE', 409);
        }

        /** @var CollaborationUserIdentity $identity */
        $identity = DB::transaction(function () use ($command, $result): CollaborationUserIdentity {
            $identity = CollaborationUserIdentity::query()->where('user_id', $command->userId)->where('platform_type', $command->platform->value)->first() ?? new CollaborationUserIdentity;

            $identity->fill([
                'tenant_id' => $command->tenantId,
                'user_id' => $command->userId,
                'platform_type' => $command->platform,
                'external_user_id' => $result->externalUserId,
                'external_email' => $result->externalEmail,
                'verified_at' => now(),
            ]);

            if ($result->userTokens !== []) {
                $identity->encrypted_oauth_tokens_json = $result->userTokens + ($identity->encrypted_oauth_tokens_json ?? []);
            }

            $identity->save();

            return $identity;
        });

        return $identity;
    }
}
