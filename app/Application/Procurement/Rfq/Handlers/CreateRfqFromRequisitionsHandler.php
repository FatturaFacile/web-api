<?php

declare(strict_types=1);

namespace App\Application\Procurement\Rfq\Handlers;

use App\Application\Procurement\Rfq\Commands\CreateRfqCommand;
use App\Application\Procurement\Rfq\Commands\CreateRfqFromRequisitionsCommand;
use App\Domain\Procurement\PurchaseRequisition\Services\MatchingLineConsolidator;
use App\Domain\Procurement\Rfq\Contracts\RequisitionSourcingAdapterInterface;
use App\Domain\Procurement\Rfq\Models\RequestForQuotation;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Support\Decimal;

/**
 * Consolidates open approved Mod 044 Purchase Requisition lines into a new draft RequestForQuotation.
 */
final readonly class CreateRfqFromRequisitionsHandler
{
    public function __construct(
        private RequisitionSourcingAdapterInterface $requisitions,
        private CreateRfqHandler $createHandler,
        private MatchingLineConsolidator $consolidator,
    ) {}

    public function handle(CreateRfqFromRequisitionsCommand $command): RequestForQuotation
    {
        return DB::transaction(function () use ($command): RequestForQuotation {
            $prLines = $this->requisitions->getQuotableLines(
                $command->tenantId,
                $command->purchaseRequisitionIds,
                $command->lineIds
            );

            if ($prLines === []) {
                throw new ProcurementRuleViolation(__('rfq.errors.no_open_requisition_lines'), 'purchase_requisition_ids');
            }

            $currency = $command->currencyCode !== null && trim($command->currencyCode) !== ''
                ? strtoupper(trim($command->currencyCode))
                : $prLines[0]['currency'];

            $singlePrId = count(array_unique($command->purchaseRequisitionIds)) === 1
                ? $command->purchaseRequisitionIds[0]
                : null;

            $rfqLines = [];
            $extraConsolidatedLocks = [];

            if ($command->consolidateMatchingItems) {
                $groups = $this->consolidator->group(array_map(static fn (array $prLine): array => [
                    'sku' => $prLine['internal_sku'],
                    'description' => $prLine['description'],
                    'uom' => $prLine['uom'],
                    'quantity' => $prLine['remaining_quantity'],
                    'date' => $prLine['required_by_date'],
                    'reference' => "PR {$prLine['requisition_number']}",
                ], $prLines));

                foreach ($groups as $group) {
                    $primary = $prLines[$group['members'][0]];
                    $isConsolidated = count($group['members']) > 1;
                    $references = array_values(array_unique($group['references']));

                    if ($isConsolidated) {
                        foreach ($group['members'] as $memberIndex) {
                            $extraConsolidatedLocks[$prLines[$memberIndex]['id']] = $prLines[$memberIndex]['remaining_quantity'];
                        }
                    }

                    $rfqLines[] = [
                        'source_requisition_line_id' => $isConsolidated ? null : $primary['id'],
                        'internal_sku' => $primary['internal_sku'],
                        'custom_item_code' => $primary['internal_sku'],
                        'description' => $primary['description'],
                        'technical_specifications' => $isConsolidated ? 'Consolidated from: '.implode(', ', $references) : null,
                        'quantity' => $group['quantity'],
                        'uom' => $primary['uom'],
                        'target_unit_price' => Decimal::cmp($primary['estimated_unit_price'], '0', 4) > 0 ? $primary['estimated_unit_price'] : null,
                        'requested_delivery_date' => $group['earliest_date'],
                    ];
                }
            } else {
                foreach ($prLines as $prLine) {
                    $rfqLines[] = [
                        'source_requisition_line_id' => $prLine['id'],
                        'internal_sku' => $prLine['internal_sku'],
                        'custom_item_code' => $prLine['internal_sku'],
                        'description' => $prLine['description'],
                        'technical_specifications' => "Source PR: {$prLine['requisition_number']}",
                        'quantity' => $prLine['remaining_quantity'],
                        'uom' => $prLine['uom'],
                        'target_unit_price' => Decimal::cmp($prLine['estimated_unit_price'], '0', 4) > 0 ? $prLine['estimated_unit_price'] : null,
                        'requested_delivery_date' => $prLine['required_by_date'],
                    ];
                }
            }

            $rfq = $this->createHandler->handle(new CreateRfqCommand(
                tenantId: $command->tenantId,
                actorUserId: $command->actorUserId,
                title: $command->title,
                description: $command->description,
                currencyCode: $currency,
                incoterms: $command->incoterms,
                submissionDeadline: $command->submissionDeadline,
                expectedDeliveryDate: $command->expectedDeliveryDate,
                evaluationWeights: $command->evaluationWeights,
                sealedBidding: $command->sealedBidding,
                purchaseRequisitionId: $singlePrId,
                costCenterId: $prLines[0]['cost_center_id'],
                notes: $command->notes,
                supplierIds: $command->supplierIds,
                lines: $rfqLines,
            ));

            if ($extraConsolidatedLocks !== []) {
                $this->requisitions->lockLinesForRfq($command->tenantId, $extraConsolidatedLocks);
            }

            return $rfq;
        });
    }
}
