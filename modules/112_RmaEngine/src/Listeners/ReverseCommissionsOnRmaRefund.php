<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Listeners;

use Modules\RmaEngine\Application\Contracts\RevenueReversalGateway;
use Modules\RmaEngine\Domain\Enums\RmaDocumentType;
use Modules\RmaEngine\Events\RmaRefundSettled;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaLinkedDocument;

/**
 * Claws back the agent commissions (Mod 041) accrued on the original invoice in proportion to the refunded share, and records the reversal on the RMA.
 */
final readonly class ReverseCommissionsOnRmaRefund
{
    public function __construct(private RevenueReversalGateway $reversals) {}

    public function handle(RmaRefundSettled $event): void
    {
        $rma = RmaAuthorization::withoutGlobalScopes()->find($event->rmaId);

        if ($rma === null) {
            return;
        }

        $result = $this->reversals->reverseCommissions($rma, $event->ratio);

        if ($result === null) {
            return;
        }

        RmaLinkedDocument::create([
            'tenant_id' => $rma->tenant_id,
            'rma_id' => $rma->id,
            'document_type' => RmaDocumentType::CommissionReversal,
            'document_id' => $result->documentId,
            'reference' => $result->reference,
            'meta' => $result->meta,
        ]);
    }
}
