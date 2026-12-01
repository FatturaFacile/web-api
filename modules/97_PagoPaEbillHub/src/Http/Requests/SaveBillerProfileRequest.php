<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PagoPaEbillHub\Domain\Enums\EbillNetwork;
use Modules\PagoPaEbillHub\Domain\Enums\FallbackChannel;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;
use Modules\SwissEbill\Domain\Enums\EbillProvider;

/**
 * Create or change the eBill biller profile of an operating company. The secrets are write-only: a missing secret keeps the stored one.
 */
final class SaveBillerProfileRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'company_id' => ['nullable', 'uuid', $this->inTenant('companies')],
            'biller_id' => [$required, 'string', 'max:20'],
            'biller_name' => [$required, 'string', 'max:160'],
            'uid_che' => ['nullable', 'string', 'max:20'],
            'vat_number_che' => ['nullable', 'string', 'max:20'],
            'network_partner' => ['sometimes', Rule::enum(EbillNetwork::class)],
            'provider' => ['sometimes', Rule::in(EbillProvider::values())],
            'api_base_url' => ['nullable', 'url:https', 'max:255'],
            'client_id' => ['nullable', 'string', 'max:190'],
            'client_secret' => ['nullable', 'string', 'max:500'],
            'signing_certificate_pem' => ['nullable', 'string', 'max:20000'],
            'private_key_pem' => ['nullable', 'string', 'max:20000'],
            'default_iban' => ['nullable', 'string', 'regex:/^CH\d{2}[A-Za-z0-9 ]{15,28}$/i'],
            'default_qr_iban' => ['nullable', 'string', 'regex:/^(CH|LI)\d{2}[A-Za-z0-9 ]{15,28}$/i'],
            'standing_approval_enabled' => ['sometimes', 'boolean'],
            'fallback_channel' => ['sometimes', Rule::enum(FallbackChannel::class)],
            'fallback_delay_hours' => ['sometimes', 'integer', 'min:0', 'max:720'],
            'attach_courtesy_pdf' => ['sometimes', 'boolean'],
            'webhook_secret' => ['nullable', 'string', 'min:16', 'max:200'],
            'active' => ['sometimes', 'boolean'],
        ];
    }
}
