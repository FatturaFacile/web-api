<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\CollectionRemittances\Http\Requests\Concerns\CollectionRules;

/**
 * Create or change a direct debit mandate. The IBAN checksum, the BIC, the creditor identifier and the B2B rules are checked by the mandate service.
 */
final class SaveMandateRequest extends FormRequest
{
    use CollectionRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'customer_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'company_bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'scheme_type' => [$required, Rule::enum(SchemeType::class)],
            'unique_mandate_reference' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:35', Rule::unique('direct_debit_mandates', 'unique_mandate_reference')->where('tenant_id', $this->tenantId())],
            'creditor_identifier' => [$required, 'string', 'max:35'],
            'debtor_iban' => [$required, 'string', 'max:42'],
            'debtor_bic' => ['nullable', 'string', 'max:11'],
            'debtor_name' => [$required, 'string', 'max:140'],
            'debtor_address' => ['nullable', 'string', 'max:500'],
            'sequence_type' => ['nullable', Rule::enum(MandateSequenceType::class)],
            'signed_at' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:today'],
            'esr_qrr_reference_prefix' => ['nullable', 'string', 'max:20', 'regex:/^\d*$/'],
            'bank_mandate_registered' => ['nullable', 'boolean'],
            'debtor_is_business' => ['nullable', 'boolean'],
            'ebill_direct_debit_active' => ['nullable', 'boolean'],
            'ebill_transition_status' => ['nullable', Rule::in(['PLANNED', 'IN_PROGRESS', 'COMPLETED'])],
        ];
    }
}
