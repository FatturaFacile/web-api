<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Listeners;

use Modules\Manufacturing\Events\MaterialConsumedEvent;
use Modules\Manufacturing\Events\OperationConfirmedEvent;
use Modules\Manufacturing\Events\SubcontractOrderReceivedEvent;
use Modules\Manufacturing\Models\MfgOperationConfirmation;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Commands\PostWipMaterialAndTimeConsumptionCommand;
use Modules\ManufacturingCosting\Application\Handlers\PostWipMaterialAndTimeConsumptionHandler;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;

/**
 * Real-time WIP costing of Mod 064 / Mod 065: every material issue (or return), every operation confirmation (labor, overhead and machine time) and every
 * subcontracted phase received is posted into the cost ledger of the production order, in the transaction of the posting itself. The amounts and the
 * journal entries are those Mod 064 already posted; only the machine setup and run cost, which Mod 064 does not know, is posted here.
 */
final readonly class PostProductionEventsToCostLedgerListener
{
    public function __construct(private PostWipMaterialAndTimeConsumptionHandler $handler) {}

    public function handleMaterialConsumed(MaterialConsumedEvent $event): void
    {
        $returned = $event->totalCost < 0;

        $this->handler->handle(new PostWipMaterialAndTimeConsumptionCommand(
            productionOrderId: $event->productionOrderId,
            entryType: $returned ? LedgerEntryType::MaterialReturn : LedgerEntryType::MaterialIssue,
            amount: Money::of(abs($event->totalCost)),
            quantity: Money::of(abs($event->quantityConsumed)),
            postingDate: substr($event->occurredAt, 0, 10),
            sourceType: 'mfg_material_event',
            sourceId: $event->eventId,
            mfgItemId: $event->componentItemId,
            description: 'Components '.($returned ? 'returned' : 'issued'),
        ));
    }

    public function handleOperationConfirmed(OperationConfirmedEvent $event): void
    {
        $confirmation = MfgOperationConfirmation::query()->find($event->confirmationId);
        $operation = MfgProductionOrderOperation::query()->with('workCenter')->find($event->productionOrderOperationId);
        if ($confirmation === null || $operation === null) {
            return;
        }

        $date = $confirmation->posting_date->toDateString();
        $journalEntryId = $confirmation->journal_entry_id !== null ? (string) $confirmation->journal_entry_id : null;
        $common = ['productionOrderId' => $event->productionOrderId, 'postingDate' => $date, 'sourceType' => 'mfg_operation_confirmation', 'sourceId' => $event->confirmationId, 'workCenterId' => (string) $operation->work_center_id];

        $this->handler->handle(new PostWipMaterialAndTimeConsumptionCommand(
            ...$common,
            entryType: LedgerEntryType::LaborTime,
            amount: $event->laborCost,
            quantity: (string) $confirmation->labor_minutes,
            minutes: (string) $confirmation->labor_minutes,
            standardRate: (string) $operation->labor_rate,
            description: 'Labor of operation '.$operation->sequence,
            journalEntryId: $journalEntryId,
        ));

        $this->handler->handle(new PostWipMaterialAndTimeConsumptionCommand(
            ...$common,
            entryType: LedgerEntryType::OverheadAbsorption,
            amount: $event->overheadCost,
            quantity: Money::add($confirmation->setup_minutes, $confirmation->run_minutes),
            standardRate: (string) $operation->overhead_rate,
            description: 'Overhead absorbed by operation '.$operation->sequence,
            journalEntryId: $journalEntryId,
        ));

        $center = $operation->workCenter;
        $machineMinutes = Money::add($confirmation->setup_minutes, $confirmation->run_minutes);
        $machineCost = Money::add(
            Money::mul(Money::div($confirmation->setup_minutes, '60'), $center?->hourly_setup_cost_rate ?? '0'),
            Money::mul(Money::div($confirmation->run_minutes, '60'), $center?->hourly_machine_run_cost_rate ?? '0'),
        );
        if (Money::isPositive($machineCost)) {
            $this->handler->handle(new PostWipMaterialAndTimeConsumptionCommand(
                ...$common,
                entryType: LedgerEntryType::MachineTime,
                amount: $machineCost,
                quantity: $machineMinutes,
                minutes: $machineMinutes,
                standardRate: Money::isPositive($machineMinutes) ? Money::div(Money::mul($machineCost, '60'), $machineMinutes) : '0',
                description: 'Machine setup and run time of operation '.$operation->sequence,
                postToGl: true,
            ));
        }
    }

    public function handleSubcontractReceived(SubcontractOrderReceivedEvent $event): void
    {
        $this->handler->handle(new PostWipMaterialAndTimeConsumptionCommand(
            productionOrderId: $event->productionOrderId,
            entryType: LedgerEntryType::SubcontractingReceipt,
            amount: $event->serviceCost,
            quantity: $event->receivedQuantity,
            postingDate: substr($event->occurredAt, 0, 10),
            sourceType: 'mfg_subcontract_order',
            sourceId: $event->eventId,
            description: 'Subcontracted phase received',
        ));
    }
}
