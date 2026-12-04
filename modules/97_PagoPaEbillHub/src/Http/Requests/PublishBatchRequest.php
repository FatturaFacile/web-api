<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * Publish existing drafts (`ids`) and/or open and publish positions for invoices (`invoice_ids`).
 */
final class PublishBatchRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'config_id' => ['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')],
            'ids' => ['nullable', 'array', 'max:200', 'required_without:invoice_ids'],
            'ids.*' => ['uuid', $this->inTenant('pagopa_debt_positions')],
            'invoice_ids' => ['nullable', 'array', 'max:200', 'required_without:ids'],
            'invoice_ids.*' => ['uuid', $this->inTenant('invoices')],
            'notify_app_io' => ['sometimes', 'boolean'],
        ];
    }
}
