<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\CollaborationWorkspace\Application\Commands\DisconnectCollaborationWorkspaceCommand;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;

/**
 * Disconnects a workspace: the tokens are erased, the integration is switched off and removed, the personal links and calendar bindings that depended
 * on it go with it and the cards still waiting for a click are closed (the approval itself stays open in the ERP).
 */
final class DisconnectCollaborationWorkspaceHandler
{
    public function handle(DisconnectCollaborationWorkspaceCommand $command): void
    {
        $integration = CollaborationWorkspaceIntegration::query()->findOrFail($command->integrationId);
        $platform = $integration->platform_type;

        DB::transaction(function () use ($integration, $platform, $command): void {
            $integration->forceFill(['encrypted_oauth_tokens_json' => null, 'is_active' => false, 'updated_by' => $command->userId])->save();
            $integration->delete();

            InteractiveApprovalCardDelivery::query()
                ->where('platform_type', $platform->value)
                ->where('card_state', CardState::PendingAction->value)
                ->update(['card_state' => CardState::Expired->value, 'updated_at' => now()]);

            CollaborationUserIdentity::query()->where('platform_type', $platform->value)->each(fn (CollaborationUserIdentity $identity): ?bool => $identity->delete());

            $provider = $platform->calendarProvider();

            if ($provider !== null) {
                CalendarSyncBinding::query()->where('provider', $provider->value)->each(fn (CalendarSyncBinding $binding): ?bool => $binding->delete());
            }
        });
    }
}
