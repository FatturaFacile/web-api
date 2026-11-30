<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use App\Support\Database\TransactionLock;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\ReconcileFeesCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\SettleDoctorFeesCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\FeeSplitCalculator;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSettlement;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSettlementItem;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;

/**
 * Settles (liquidates) the fees of a doctor: only the collected, not yet settled part of the accrued shares is paid, in one statement. The collection is
 * reconciled with the invoice payments first, so a payout never runs ahead of the cash received.
 */
final class SettleDoctorFeesHandler
{
    public function __construct(
        private readonly ReconcileFeesHandler $reconciler,
        private readonly FeeSplitCalculator $calculator,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @throws ClinicException staff_not_found, nothing_to_settle
     */
    public function handle(SettleDoctorFeesCommand $command): DoctorFeeSettlement
    {
        $member = ClinicStaffMember::query()->find($command->staffMemberId);

        if ($member === null) {
            throw ClinicException::because('staff_not_found', [], 404);
        }

        $this->reconciler->handle(new ReconcileFeesCommand(null));

        return DB::transaction(function () use ($member, $command): DoctorFeeSettlement {
            TransactionLock::acquire('fee_settlement_'.$member->id);

            $lines = [];
            $total = 0;

            foreach (DoctorFeeSplit::query()->where('clinic_staff_member_id', $member->id)->where('status', '!=', 'settled')->lockForUpdate()->get() as $split) {
                $due = $this->calculator->liquidatableCents((int) round((float) $split->collected_amount * 100), (int) round((float) $split->settled_amount * 100));

                if ($due > 0) {
                    $lines[] = [$split, $due];
                    $total += $due;
                }
            }

            if ($lines === []) {
                throw ClinicException::because('nothing_to_settle');
            }

            $settlement = DoctorFeeSettlement::query()->create([
                'tenant_id' => $member->tenant_id,
                'clinic_staff_member_id' => $member->id,
                'statement_number' => $this->nextNumber((string) $member->tenant_id),
                'total_amount' => $total / 100,
                'currency' => $lines[0][0]->currency,
                'status' => 'settled',
                'settled_on' => now()->toDateString(),
                'settled_by' => $command->userId,
            ]);

            foreach ($lines as [$split, $due]) {
                $settled = (int) round((float) $split->settled_amount * 100) + $due;
                $accrued = (int) round((float) $split->accrued_amount * 100);
                $collected = (int) round((float) $split->collected_amount * 100);

                $split->update(['settled_amount' => $settled / 100, 'status' => $this->calculator->status($accrued, $collected, $settled)->value]);

                DoctorFeeSettlementItem::query()->create([
                    'tenant_id' => $member->tenant_id,
                    'doctor_fee_settlement_id' => $settlement->id,
                    'doctor_fee_split_id' => $split->id,
                    'amount' => $due / 100,
                ]);
            }

            $this->audit->event('FEES_SETTLED', $settlement, ['staff_member_id' => (string) $member->id, 'total' => $total / 100, 'lines' => count($lines)]);

            return $settlement->load('items');
        });
    }

    private function nextNumber(string $tenantId): string
    {
        $count = DoctorFeeSettlement::query()->withoutGlobalScopes()->where('tenant_id', $tenantId)->withTrashed()->count() + 1;

        return config('outpatient_surgery_clinic.fees.statement_prefix', 'FEE').'-'.now()->format('Y').'-'.str_pad((string) $count, 4, '0', STR_PAD_LEFT);
    }
}
