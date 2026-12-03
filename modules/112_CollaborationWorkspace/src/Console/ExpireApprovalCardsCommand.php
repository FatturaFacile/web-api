<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Console\Command;
use Modules\CollaborationWorkspace\Application\Services\ApprovalCardUpdater;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;
use Throwable;

/**
 * Closes the approval cards that waited longer than their expiry: the card becomes "expired" and is replaced in place by a line that sends the approver to
 * the ERP. The approval itself stays open (its own escalation rules of Mod 006 keep running).
 */
final class ExpireApprovalCardsCommand extends Command
{
    protected $signature = 'collaboration:expire-cards';

    protected $description = 'Expire the approval cards of the chats that were not actioned in time.';

    public function handle(TenantContext $tenants, ApprovalCardUpdater $updater): int
    {
        $expired = 0;

        $due = InteractiveApprovalCardDelivery::query()->withoutGlobalScope(TenantScope::class)
            ->where('card_state', CardState::PendingAction->value)->whereNotNull('expires_at')->where('expires_at', '<=', now())->whereNotNull('tenant_id')->get();

        foreach ($due as $delivery) {
            $tenant = Tenant::query()->find($delivery->tenant_id);

            if ($tenant === null) {
                continue;
            }

            try {
                $tenants->runWithTenant($tenant, function () use ($delivery, $updater): void {
                    $delivery->forceFill(['card_state' => CardState::Expired])->save();
                    $updater->push($delivery, $updater->handledElsewherePayload($delivery, 'expired', now()));
                });
                $expired++;
            } catch (Throwable $exception) {
                report($exception);
            }
        }

        $this->info($expired.' approval card(s) expired.');

        return self::SUCCESS;
    }
}
