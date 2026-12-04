<?php

declare(strict_types=1);

namespace Modules\Contracts\Services;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Enterprise\EventBus\Contracts\EventBusInterface;
use Illuminate\Support\Facades\DB;
use Modules\Contracts\Application\Commands\ExecuteContractRenewalAndIndexationCommand;
use Modules\Contracts\Application\Commands\ExecuteContractRenewalAndIndexationHandler;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Domain\Enums\RenewalType;
use Modules\Contracts\Events\ClmContractObligationOverdueEvent;
use Modules\Contracts\Events\ContractCancellationDeadlineEscalatedEvent;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractDeadlineEscalation;
use Modules\Platform\Services\TenantNotifier;

/**
 * Daily CLM escalation & compliance pass for a tenant:
 * - Dispatches idempotent Mod 008 alerts at 90, 60, and 30 days before last_valid_cancellation_date.
 * - Auto-renews & indexes AutoRenewEvergreen contracts past their cancellation deadline without notice.
 * - Expires FixedTerm contracts past initial_end_date.
 * - Marks past-due obligations as Overdue and notifies owner_user_id via Mod 008.
 */
final readonly class ClmDeadlineEscalationService
{
    /** @var list<int> */
    private const array EscalationThresholds = [90, 60, 30];

    /** @var list<string> */
    private const array EscalationRoles = ['owner', 'admin', 'accountant', 'legal', 'procurement_manager', 'cfo'];

    public function __construct(
        private TenantNotifier $notifier,
        private EventBusInterface $events,
        private ExecuteContractRenewalAndIndexationHandler $renewalHandler,
    ) {}

    /**
     * @return array{escalations: int, auto_renewed: int, expired: int, overdue_obligations: int}
     */
    public function run(string $tenantId, CarbonImmutable $today): array
    {
        $escalations = 0;
        $autoRenewed = 0;
        $expired = 0;
        $overdueObligations = 0;

        $recipientIds = $this->resolveRecipientUserIds($tenantId);

        $contracts = ContractAgreement::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->where('status', ContractAgreementStatus::Active->value)
            ->get();

        foreach ($contracts as $contract) {
            if ($contract->last_valid_cancellation_date !== null) {
                $daysLeft = (int) $today->startOfDay()->diffInDays($contract->last_valid_cancellation_date->startOfDay(), false);

                foreach (self::EscalationThresholds as $threshold) {
                    if ($daysLeft >= 0 && $daysLeft <= $threshold && $this->shouldSendThreshold($daysLeft, $threshold)) {
                        if ($this->dispatchEscalation($tenantId, $contract, $threshold, $daysLeft, $recipientIds)) {
                            $escalations++;
                        }
                    }
                }

                if ($contract->renewal_type === RenewalType::AutoRenewEvergreen
                    && $contract->last_valid_cancellation_date->lt($today)
                    && $contract->notice_sent_date === null
                    && ! empty($contract->renewal_term_months)) {
                    $this->renewalHandler->handle(new ExecuteContractRenewalAndIndexationCommand(
                        contractId: $contract->id,
                        isAutomatic: true,
                    ));
                    $autoRenewed++;

                    continue;
                }
            }

            if ($contract->renewal_type === RenewalType::FixedTerm
                && $contract->initial_end_date !== null
                && $contract->initial_end_date->lt($today)) {
                $contract->update(['status' => ContractAgreementStatus::Expired]);
                $expired++;
            }
        }

        $dueObligations = ClmContractObligation::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->whereIn('status', [ObligationStatus::Pending->value, ObligationStatus::InProgress->value])
            ->whereDate('due_date', '<', $today->toDateString())
            ->get();

        foreach ($dueObligations as $obligation) {
            DB::transaction(function () use ($tenantId, $obligation, $recipientIds, &$overdueObligations): void {
                $obligation->update([
                    'status' => ObligationStatus::Overdue,
                    'overdue_notified_at' => $obligation->overdue_notified_at ?? now(),
                ]);

                $targets = array_values(array_unique(array_filter([
                    $obligation->owner_user_id,
                    ...$recipientIds,
                ])));

                $this->notifier->notify(
                    $tenantId,
                    'contracts.clm.obligation_overdue',
                    __('contracts.clm.notifications.obligation_overdue_title', ['title' => $obligation->title]),
                    __('contracts.clm.notifications.obligation_overdue_body', [
                        'title' => $obligation->title,
                        'due_date' => $obligation->due_date->toDateString(),
                    ]),
                    "/clm/contracts/{$obligation->contract_id}",
                    $targets === [] ? null : $targets,
                );

                $this->events->publishAndDispatch(new ClmContractObligationOverdueEvent(
                    obligationId: $obligation->id,
                    contractId: $obligation->contract_id,
                    title: $obligation->title,
                    dueDate: $obligation->due_date->toDateString(),
                    ownerUserId: $obligation->owner_user_id,
                    tenantId: $tenantId,
                ));

                $overdueObligations++;
            });
        }

        return [
            'escalations' => $escalations,
            'auto_renewed' => $autoRenewed,
            'expired' => $expired,
            'overdue_obligations' => $overdueObligations,
        ];
    }

    private function shouldSendThreshold(int $daysLeft, int $threshold): bool
    {
        return match ($threshold) {
            90 => $daysLeft <= 90 && $daysLeft > 60,
            60 => $daysLeft <= 60 && $daysLeft > 30,
            30 => $daysLeft <= 30 && $daysLeft >= 0,
            default => false,
        };
    }

    /**
     * @param  list<string>  $recipientIds
     */
    private function dispatchEscalation(
        string $tenantId,
        ContractAgreement $contract,
        int $thresholdDays,
        int $daysLeft,
        array $recipientIds,
    ): bool {
        $targetDate = $contract->last_valid_cancellation_date?->toDateString();
        if ($targetDate === null) {
            return false;
        }

        $alreadySent = ContractDeadlineEscalation::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->where('contract_id', $contract->id)
            ->where('threshold_days', $thresholdDays)
            ->whereDate('target_cancellation_date', $targetDate)
            ->exists();

        if ($alreadySent) {
            return false;
        }

        $targets = array_values(array_unique(array_filter([
            $contract->owner_user_id,
            ...$recipientIds,
        ])));

        ContractDeadlineEscalation::withoutGlobalScopes()->create([
            'tenant_id' => $tenantId,
            'contract_id' => $contract->id,
            'threshold_days' => $thresholdDays,
            'target_cancellation_date' => $targetDate,
            'notified_at' => now(),
            'notified_user_ids' => $targets,
            'channel' => 'mod_008_platform',
        ]);

        $this->notifier->notify(
            $tenantId,
            'contracts.clm.cancellation_deadline',
            __('contracts.clm.notifications.cancellation_deadline_title', [
                'number' => $contract->contract_number,
                'days' => $thresholdDays,
            ]),
            __('contracts.clm.notifications.cancellation_deadline_body', [
                'title' => $contract->title,
                'number' => $contract->contract_number,
                'deadline' => $targetDate,
                'days_left' => $daysLeft,
            ]),
            "/clm/contracts/{$contract->id}",
            $targets === [] ? null : $targets,
        );

        $this->events->publishAndDispatch(new ContractCancellationDeadlineEscalatedEvent(
            contractId: $contract->id,
            thresholdDays: $thresholdDays,
            targetCancellationDate: $targetDate,
            tenantId: $tenantId,
        ));

        return true;
    }

    /**
     * @return list<string>
     */
    private function resolveRecipientUserIds(string $tenantId): array
    {
        $tenant = Tenant::query()->find($tenantId);
        if ($tenant === null) {
            return [];
        }

        return $tenant->users()
            ->wherePivotIn('role', self::EscalationRoles)
            ->pluck('users.id')
            ->map(static fn (mixed $id): string => (string) $id)
            ->values()
            ->all();
    }
}
