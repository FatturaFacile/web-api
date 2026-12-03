<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollectionRemittances\Application\Commands\CreateInvoiceAdvanceOrFactoringBatchCommand;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Http\Requests\Concerns\CollectionRules;

/**
 * Invoice advance (SBF) or factoring batch: the type is one of the financing types and the factoring names its factor.
 */
final class StoreFinancingBatchRequest extends FormRequest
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
        return [
            'company_bank_account_id' => ['required', 'uuid', $this->inTenant('bank_accounts')],
            'batch_type' => ['required', Rule::in([BatchType::INVOICE_ADVANCE_SBF->value, BatchType::FACTORING_PRO_SOLUTO->value, BatchType::FACTORING_PRO_SOLVENDO->value])],
            'installment_ids' => ['required', 'array', 'min:1', 'max:500'],
            'installment_ids.*' => ['uuid', 'distinct'],
            'remittance_date' => ['required', 'date_format:Y-m-d'],
            'execution_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:remittance_date'],
            'advance_percentage' => ['nullable', 'numeric', 'min:1', 'max:100'],
            'bank_credit_line_id' => ['nullable', 'uuid', $this->inTenant('bank_credit_lines')],
            'factor_name' => ['nullable', 'string', 'max:140', 'required_if:batch_type,FACTORING_PRO_SOLUTO,FACTORING_PRO_SOLVENDO'],
            'factor_iban' => ['nullable', 'string', 'max:34'],
            'grace_days' => ['nullable', 'integer', 'min:0', 'max:60'],
        ];
    }

    public function toCommand(?string $userId): CreateInvoiceAdvanceOrFactoringBatchCommand
    {
        $data = $this->validated();

        return new CreateInvoiceAdvanceOrFactoringBatchCommand(
            bankAccountId: (string) $data['company_bank_account_id'],
            batchType: BatchType::from((string) $data['batch_type']),
            installmentIds: array_values($data['installment_ids']),
            remittanceDate: (string) $data['remittance_date'],
            executionDate: (string) $data['execution_date'],
            advancePercentage: isset($data['advance_percentage']) ? (string) $data['advance_percentage'] : null,
            creditLineId: $data['bank_credit_line_id'] ?? null,
            factorName: $data['factor_name'] ?? null,
            factorIban: $data['factor_iban'] ?? null,
            graceDays: (int) ($data['grace_days'] ?? 5),
            userId: $userId,
        );
    }
}
