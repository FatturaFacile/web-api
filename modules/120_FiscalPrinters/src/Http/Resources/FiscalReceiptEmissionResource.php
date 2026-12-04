<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * A fiscal receipt with the VAT breakdown. The detail view (`detail` additional) adds the raw payload sent to the device and the raw answer; a receipt
 * of a device behind the local bridge always carries the payload, which is what the bridge has to print.
 *
 * @mixin FiscalReceiptEmission
 */
final class FiscalReceiptEmissionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $detail = (bool) ($this->additional['detail'] ?? false);

        return [
            'id' => $this->id,
            'pos_order_id' => $this->pos_order_id,
            'fiscal_device_id' => $this->fiscal_device_id,
            'device' => $this->whenLoaded('device', fn (): array => [
                'id' => $this->device->id,
                'name' => $this->device->name,
                'country_code' => $this->device->country_code,
                'driver_protocol' => $this->device->driver_protocol->value,
            ]),
            'document_type' => $this->document_type->value,
            'z_closure_number' => $this->z_closure_number,
            'receipt_progressive_number' => $this->receipt_progressive_number,
            'lottery_code' => $this->lottery_code,
            'customer_tax_id_for_invoice' => $this->customer_tax_id_for_invoice,
            'original_emission_id' => $this->original_emission_id,
            'original_matricola_rt' => $this->original_matricola_rt,
            'original_emission_date' => $this->original_emission_date?->toDateString(),
            'original_z_closure_number' => $this->original_z_closure_number,
            'original_receipt_number' => $this->original_receipt_number,
            'cash_amount' => $this->cash_amount,
            'electronic_amount' => $this->electronic_amount,
            'cash_rounding_delta' => $this->cash_rounding_delta,
            'total_amount' => $this->total_amount,
            'vat_breakdown' => $this->vat_breakdown_json ?? [],
            'transmission_status' => $this->transmission_status->value,
            'emitted_at' => $this->emitted_at?->toIso8601String(),
            'voided' => $this->document_type === ReceiptDocumentType::SaleReceipt && (bool) ($this->getAttribute('voided_flag') ?? false),
            'void_reason' => $this->void_reason,
            'lines' => $detail ? ($this->lines_json ?? []) : null,
            'raw_request_payload' => $detail || $this->transmission_status === EmissionTransmissionStatus::Pending ? $this->raw_request_payload : null,
            'raw_device_response' => $detail ? $this->raw_device_response : null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
