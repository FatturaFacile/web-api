<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Carbon\CarbonImmutable;
use Enterprise\EventBus\Contracts\EventBusInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Events\ContractTerminationNoticeRecordedEvent;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Services\ClmDmsBridgeService;

final readonly class RecordContractTerminationNoticeHandler
{
    public function __construct(
        private ClmDmsBridgeService $dmsBridge,
        private EventBusInterface $events,
    ) {}

    public function handle(RecordContractTerminationNoticeCommand $command): ContractAgreement
    {
        return DB::transaction(function () use ($command): ContractAgreement {
            $contract = ContractAgreement::query()->lockForUpdate()->findOrFail($command->contractId);

            if (! in_array($contract->status, [ContractAgreementStatus::Active, ContractAgreementStatus::PendingSignature], true)) {
                throw ValidationException::withMessages([
                    'status' => __('contracts.clm.invalid_status_for_notice'),
                ]);
            }

            $noticeDate = CarbonImmutable::parse($command->noticeSentDate)->startOfDay();
            $deadline = $contract->last_valid_cancellation_date;
            $isLate = $deadline !== null && $noticeDate->gt($deadline);

            if ($command->strictDeadlineCheck && $isLate) {
                throw ValidationException::withMessages([
                    'notice_sent_date' => __('contracts.clm.notice_after_cancellation_deadline', [
                        'deadline' => $deadline->toDateString(),
                    ]),
                ]);
            }

            $contract->update([
                'notice_sent_date' => $noticeDate->toDateString(),
                'notice_method' => $command->noticeMethod,
                'notice_protocol_reference' => $command->protocolReference,
                'notice_attachment_id' => $command->attachmentId,
                'notice_is_late' => $isLate,
                'status' => ContractAgreementStatus::NoticeGiven,
                'updated_by' => $command->actorUserId,
            ]);

            $this->dmsBridge->recordVersionSnapshot(
                $contract,
                $isLate ? 'Termination notice recorded (after cancellation deadline)' : 'Termination notice recorded',
                [
                    'notice_sent_date' => $noticeDate->toDateString(),
                    'notice_method' => $command->noticeMethod,
                    'protocol_reference' => $command->protocolReference,
                    'is_late_notice' => $isLate,
                ],
                $command->attachmentId,
                $command->actorUserId,
            );

            $this->events->publishAndDispatch(new ContractTerminationNoticeRecordedEvent(
                contractId: $contract->id,
                noticeSentDate: $noticeDate->toDateString(),
                noticeMethod: $command->noticeMethod,
                isLateNotice: $isLate,
                tenantId: (string) $contract->tenant_id,
            ));

            return $contract->fresh(['clauses', 'versions', 'obligations', 'linkedRecords', 'signatureWorkflows']);
        });
    }
}
