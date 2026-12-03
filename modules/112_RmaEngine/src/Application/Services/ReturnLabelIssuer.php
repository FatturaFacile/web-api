<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Modules\RmaEngine\Application\Contracts\ReturnLabelGateway;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\RmaDocumentType;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaLinkedDocument;

/**
 * Books the prepaid return waybill of an approved return with the carrier, stores tracking number, barcode and label address on the return
 * and moves it to InTransit. Runs inside the transaction of the command, on a locked return.
 */
final readonly class ReturnLabelIssuer
{
    public function __construct(private ReturnLabelGateway $labels, private RmaStateMachine $machine) {}

    public function issue(RmaAuthorization $rma, string $carrierCode, ?string $userId): RmaAuthorization
    {
        if ($rma->status !== RmaStatus::Approved) {
            throw RmaError::on('status', 'label.not_approved');
        }

        $label = $this->labels->generate($rma, $carrierCode);
        $rma->update([
            'carrier_code' => $label->carrierCode,
            'tracking_number' => $label->trackingNumber,
            'rma_barcode' => $label->barcode,
            'return_label_url' => '/api/v1/rma-engine/rmas/'.$rma->id.'/label',
        ]);

        RmaLinkedDocument::create([
            'tenant_id' => $rma->tenant_id,
            'rma_id' => $rma->id,
            'document_type' => RmaDocumentType::ReturnLabel,
            'reference' => $label->trackingNumber,
            'meta' => ['carrier_code' => $label->carrierCode, 'tracking_url' => $label->trackingUrl],
        ]);

        return $this->machine->transition($rma, RmaStatus::InTransit, $userId, null, ['carrier_code' => $label->carrierCode, 'tracking_number' => $label->trackingNumber]);
    }
}
