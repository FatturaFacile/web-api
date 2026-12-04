<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiscalPrinters\Domain\Enums\ClosureTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;

/**
 * The filters of the lists of the module (devices, receipts, closures). Each list reads only the ones it knows.
 */
final class ListFiscalRecordsRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'country_code' => ['nullable', 'string', Rule::in(['IT', 'CH'])],
            'status' => ['nullable', 'string', Rule::in(DeviceStatus::values())],
            'q' => ['nullable', 'string', 'max:100'],
            'fiscal_device_id' => ['nullable', 'uuid'],
            'document_type' => ['nullable', 'string', Rule::in(ReceiptDocumentType::values())],
            'transmission_status' => ['nullable', 'string', Rule::in(array_merge(ClosureTransmissionStatus::values(), ['Sent', 'Simulated', 'Failed']))],
            'from' => ['nullable', 'date_format:Y-m-d'],
            'to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:from'],
            'per_page' => ['nullable', 'integer', 'between:1,100'],
        ];
    }
}
