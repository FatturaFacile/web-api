<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ArubaEInvoicing\Models\ArubaNotification;

/**
 * @mixin ArubaNotification
 */
final class ArubaNotificationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'transmission_id' => $this->aruba_transmission_id,
            'direction' => $this->direction,
            'notify_type' => $this->notify_type,
            'filename' => $this->filename,
            'invoice_filename' => $this->invoice_filename,
            'sdi_id' => $this->sdi_id,
            'result' => $this->result,
            'outcome_code' => $this->outcome_code,
            'notified_at' => $this->notified_at?->toIso8601String(),
            'xml_content' => $request->boolean('with_xml') ? $this->xml_content : null,
        ];
    }
}
