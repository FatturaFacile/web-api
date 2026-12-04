<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\RmaEngine\Application\Commands\SettleRmaFinancialResolutionCommand;
use Modules\RmaEngine\Domain\Enums\FinancialResolution;

/**
 * Used by both the settlement preview and the settlement itself.
 */
final class SettleRmaRequest extends FormRequest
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
            'resolutions' => ['sometimes', 'array', 'max:200'],
            'resolutions.*.line_id' => ['required', 'uuid'],
            'resolutions.*.financial_resolution' => ['required', Rule::in(FinancialResolution::values())],
            'resolutions.*.restocking_fee_percent' => ['nullable', 'numeric', 'between:0,100'],
            'resolutions.*.replacement_product_id' => ['nullable', 'uuid'],
            'issue_credit_note_now' => ['sometimes', 'boolean'],
            'refund_method' => ['sometimes', Rule::in([SettleRmaFinancialResolutionCommand::RefundCreditNoteOnly, SettleRmaFinancialResolutionCommand::RefundBankTransfer])],
            'refund_iban' => ['nullable', 'string', 'max:34'],
        ];
    }
}
