<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Modules\CollaborationWorkspace\Application\Commands\SendTeamsOrSlackAdaptiveApprovalCardCommand;
use Modules\CollaborationWorkspace\Application\Services\ApprovalCardDataFactory;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;
use Modules\Workflow\Models\WorkflowInstanceStep;
use Throwable;

/**
 * Delivers the approval card of a pending step. One card per step, recipient and platform (a repeated event sends nothing twice); a recipient who did not
 * link the platform account gets no card there and keeps the ERP inbox. A failing platform never stops the other one and never blocks the approval.
 */
final class SendTeamsOrSlackAdaptiveApprovalCardHandler
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly ChatPlatforms $platforms,
        private readonly ApprovalCardDataFactory $cards,
    ) {}

    /**
     * @return int the number of cards sent
     */
    public function handle(SendTeamsOrSlackAdaptiveApprovalCardCommand $command): int
    {
        $tenant = Tenant::query()->find($command->tenantId);

        if ($tenant === null) {
            return 0;
        }

        return (int) $this->tenants->runWithTenant($tenant, fn (): int => $this->send($command->stepId));
    }

    private function send(string $stepId): int
    {
        $step = WorkflowInstanceStep::query()->with('instance')->find($stepId);

        if ($step === null || $step->status !== 'pending' || $step->instance === null) {
            return 0;
        }

        $integrations = CollaborationWorkspaceIntegration::query()->where('is_active', true)
            ->whereIn('platform_type', ['microsoft_teams_entra_graph', 'slack_app'])->get();

        if ($integrations->isEmpty()) {
            return 0;
        }

        $sent = 0;

        foreach ($this->recipients($step) as $userId) {
            $user = User::query()->find($userId);

            if ($user === null) {
                continue;
            }

            foreach ($integrations as $integration) {
                $identity = CollaborationUserIdentity::query()
                    ->where('user_id', $userId)->where('platform_type', $integration->platform_type->value)->whereNotNull('verified_at')->first();

                if ($identity !== null && $this->deliver($step, $user, $integration, $identity)) {
                    $sent++;
                }
            }
        }

        return $sent;
    }

    /**
     * @return list<string>
     */
    private function recipients(WorkflowInstanceStep $step): array
    {
        if ($step->assigned_user_id !== null) {
            return [(string) $step->assigned_user_id];
        }

        if ($step->assigned_role === null) {
            return [];
        }

        return DB::table('tenant_user')->where('tenant_id', $step->tenant_id)->where('role', $step->assigned_role)->whereNull('suspended_at')
            ->pluck('user_id')->map(static fn (mixed $id): string => (string) $id)->all();
    }

    private function deliver(WorkflowInstanceStep $step, User $user, CollaborationWorkspaceIntegration $integration, CollaborationUserIdentity $identity): bool
    {
        $platform = $integration->platform_type;
        $exists = InteractiveApprovalCardDelivery::query()->where('approval_step_id', $step->id)->where('recipient_user_id', $user->id)->where('platform_type', $platform->value)->exists();

        if ($exists) {
            return false;
        }

        $locale = in_array((string) $user->locale, ['it', 'de', 'fr', 'en'], true) ? (string) $user->locale : 'it';
        $ttl = now()->addHours((int) config('collaboration_workspace.cards.ttl_hours', 72));

        $delivery = new InteractiveApprovalCardDelivery;
        $delivery->fill([
            'tenant_id' => $step->tenant_id,
            'approval_instance_id' => $step->workflow_instance_id,
            'approval_step_id' => $step->id,
            'recipient_user_id' => $user->id,
            'platform_type' => $platform,
            'card_state' => CardState::PendingAction,
            'locale' => $locale,
            'expires_at' => $step->due_at !== null && $step->due_at->lessThan($ttl) ? $step->due_at : $ttl,
        ])->save();

        try {
            $payload = $this->platforms->renderer($platform)->approval($this->cards->make($step->instance, (string) $delivery->id, $locale));
            $reference = $this->platforms->client($platform)->sendDirect($integration, $identity->external_user_id, $payload);

            $delivery->forceFill(['external_channel_or_chat_id' => $reference->channelId, 'external_message_id' => $reference->messageId])->save();

            return true;
        } catch (Throwable $exception) {
            // Nothing reached the person: the record is removed so the next attempt can deliver, the approval is untouched.
            Log::warning('Approval card could not be delivered.', ['platform' => $platform->value, 'step_id' => $step->id, 'error' => $exception->getMessage()]);
            $delivery->forceDelete();

            return false;
        }
    }
}
