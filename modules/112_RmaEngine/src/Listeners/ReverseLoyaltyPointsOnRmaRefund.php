<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Listeners;

use Modules\RmaEngine\Application\Contracts\RevenueReversalGateway;
use Modules\RmaEngine\Domain\Enums\RmaDocumentType;
use Modules\RmaEngine\Events\RmaRefundSettled;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaLinkedDocument;

/**
 * Takes back the loyalty points (Mod 088) earned on the original POS sale in proportion to the refunded share, and records the reversal on the RMA.
 */
final readonly class ReverseLoyaltyPointsOnRmaRefund
{
    public function __construct(private RevenueReversalGateway $reversals) {}

    public function handle(RmaRefundSettled $event): void
    {
        $rma = RmaAuthorization::withoutGlobalScopes()->find($event->rmaId);

        if ($rma === null) {
            return;
        }

        $result = $this->reversals->reverseLoyaltyPoints($rma, $event->ratio);

        if ($result === null) {
            return;
        }

        RmaLinkedDocument::create([
            'tenant_id' => $rma->tenant_id,
            'rma_id' => $rma->id,
            'document_type' => RmaDocumentType::LoyaltyReversal,
            'document_id' => $result->documentId,
            'reference' => $result->reference,
            'meta' => $result->meta,
        ]);
    }
}
