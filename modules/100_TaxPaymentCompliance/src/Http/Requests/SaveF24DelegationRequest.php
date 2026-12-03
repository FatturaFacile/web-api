<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Section;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;

/** Create or change an F24 delegation with its lines and credit offsets. */
final class SaveF24DelegationRequest extends FormRequest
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
            'model_type' => ['sometimes', Rule::in(F24ModelType::values())],
            'payment_due_date' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'date'],
            'taxpayer_fiscal_code' => ['nullable', 'string', 'max:16'],
            'vat_number' => ['nullable', 'string', 'max:20'],
            'taxpayer_name' => ['nullable', 'string', 'max:100'],
            'transmission_channel' => ['nullable', Rule::in(TransmissionChannel::values())],
            'bank_account_id' => ['nullable', 'uuid'],
            'lines' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:200'],
            'lines.*.section' => ['required', Rule::in(F24Section::values())],
            'lines.*.tax_code' => ['required', 'string', 'max:12'],
            'lines.*.entity_code' => ['nullable', 'string', 'max:20'],
            'lines.*.installment' => ['nullable', 'string', 'max:8'],
            'lines.*.reference_number' => ['nullable', 'string', 'max:20'],
            'lines.*.reference_year' => ['nullable', 'string', 'max:4'],
            'lines.*.debit_amount' => ['nullable', 'numeric', 'min:0', 'max:999999999999.99'],
            'lines.*.credit_amount' => ['nullable', 'numeric', 'min:0', 'max:999999999999.99'],
            'lines.*.tax_credit_id' => ['nullable', 'uuid'],
            'lines.*.ravvedimento_reference_id' => ['nullable', 'uuid'],
            'lines.*.source' => ['nullable', 'string', 'max:30'],
            'lines.*.source_id' => ['nullable', 'uuid'],
        ];
    }
}
