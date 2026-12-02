<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Modules\Cmms\Application\Contracts\RequisitionGateway;
use Modules\Procurement\DTOs\CreatePurchaseRequisitionDTO;
use Modules\Procurement\Services\ProcurementService;

/**
 * Hands the spare parts to reorder to the procurement module as a draft purchase requisition (gapless number, audit entry, spend control), ready for the
 * normal approval workflow.
 */
final class ProcurementRequisitionGateway implements RequisitionGateway
{
    public function __construct(private readonly ProcurementService $procurement) {}

    public function createDraft(string $requestorUserId, string $title, string $requiredBy, array $lines, string $notes): string
    {
        $requisition = $this->procurement->createRequisition(new CreatePurchaseRequisitionDTO(
            title: $title,
            requestorUserId: $requestorUserId,
            requiredByDate: $requiredBy,
            lines: array_map(static fn (array $line): array => [
                'description' => $line['description'],
                'quantity' => $line['quantity'],
                'uom' => $line['uom'],
                'estimated_unit_price' => $line['unit_price'],
                'suggested_supplier_id' => $line['supplier_id'],
            ], $lines),
            urgency: 'high',
            notes: $notes,
            userId: $requestorUserId,
        ));

        return (string) $requisition->id;
    }
}
