<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Run of the reconciliation of a distributor bill.
 */
final class RunReconciliationRequest extends FormRequest
{
    use MspRules;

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
            'distributor_invoice_id' => ['required', 'uuid', $this->inTenant('msp_distributor_invoices')],
            'min_margin_percent' => ['nullable', 'numeric', 'between:0,99'],
        ];
    }
}
