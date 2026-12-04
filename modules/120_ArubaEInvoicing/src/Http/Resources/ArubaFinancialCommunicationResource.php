<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ArubaEInvoicing\Models\ArubaFinancialCommunication;

/**
 * @mixin ArubaFinancialCommunication
 */
final class ArubaFinancialCommunicationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'comunication_type' => $this->comunication_type,
            'request_id' => $this->request_id,
            'file_name' => $this->file_name,
            'file_id' => $this->file_id,
            'status' => $this->status,
            'result' => $this->result,
            'notify_result' => $this->notify_result,
            'elaborated_result' => $this->elaborated_result,
            'receipt_at' => $this->receipt_at?->toIso8601String(),
            'pdd_available' => $this->pdd_available,
            'has_pdd' => $this->pdd_path !== null,
            'error' => $this->error,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'last_checked_at' => $this->last_checked_at?->toIso8601String(),
        ];
    }
}
