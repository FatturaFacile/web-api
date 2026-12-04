<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Commands\ApproveRmaAndGenerateReturnLabelCommand;
use Modules\RmaEngine\Application\Services\ReturnLabelIssuer;
use Modules\RmaEngine\Application\Services\RmaPolicyResolver;
use Modules\RmaEngine\Application\Services\RmaStateMachine;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Approves (or rejects) a return. An approval fixes the approved quantity of every line, books the prepaid return waybill with the carrier
 * (Swiss Post, DHL, BRT, GLS) when asked to, and moves the return to Approved / InTransit; the status change notifies the customer channels.
 */
final readonly class ApproveRmaAndGenerateReturnLabelHandler
{
    public function __construct(
        private RmaStateMachine $machine,
        private ReturnLabelIssuer $labels,
        private RmaPolicyResolver $policies,
    ) {}

    public function handle(ApproveRmaAndGenerateReturnLabelCommand $command): RmaAuthorization
    {
        return DB::transaction(function () use ($command): RmaAuthorization {
            $rma = RmaAuthorization::query()->with('lines')->whereKey($command->rmaId)->lockForUpdate()->firstOrFail();

            if ($command->rejectionReason !== null) {
                $rma->update(['rejection_reason' => $command->rejectionReason]);

                return $this->machine->transition($rma, RmaStatus::Rejected, $command->userId, $command->rejectionReason)->load('lines');
            }

            $approved = collect($command->lines)->keyBy(static fn (array $line): string => (string) $line['line_id']);

            foreach ($approved->keys() as $lineId) {
                if (! $rma->lines->contains('id', $lineId)) {
                    throw RmaError::on('lines', 'approve.line_not_of_rma');
                }
            }

            $any = false;

            foreach ($rma->lines as $line) {
                $quantity = $approved->isEmpty() ? $line->requested_qty : Decimal::round($approved->get((string) $line->id)['approved_qty'] ?? '0', 4);

                if (Decimal::compare($quantity, '0') < 0 || Decimal::compare($quantity, $line->requested_qty) > 0) {
                    throw RmaError::on('lines', 'approve.quantity_exceeds', ['line' => (string) $line->description]);
                }

                $any = $any || Decimal::isPositive($quantity);
                $line->update(['approved_qty' => $quantity]);
            }

            if (! $any) {
                throw RmaError::on('lines', 'approve.nothing_approved');
            }

            if ($command->warehouseId !== null) {
                $rma->update(['warehouse_id' => $command->warehouseId]);
            }

            $this->machine->transition($rma, RmaStatus::Approved, $command->userId);
            $carrier = $command->carrierCode ?? $rma->carrier_code ?? $this->policies->for((string) $rma->tenant_id, $rma->legal_entity_id)->default_carrier_code;

            if ($command->generateLabel && $carrier !== null) {
                $this->labels->issue($rma, $carrier, $command->userId);
            }

            return $rma->refresh()->load('lines');
        });
    }
}
