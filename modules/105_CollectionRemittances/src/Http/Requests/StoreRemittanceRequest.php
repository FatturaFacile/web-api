<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollectionRemittances\Application\Commands\GenerateCollectionRemittanceFileCommand;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Http\Requests\Concerns\CollectionRules;

/**
 * Create (or simulate) a remittance from open installments. For the advance and factoring types the credit line and the factor are stated too.
 */
final class StoreRemittanceRequest extends FormRequest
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
            'batch_type' => ['required', Rule::enum(BatchType::class)],
            'accounting_mode' => ['nullable', Rule::enum(AccountingMode::class)],
            'installment_ids' => ['required', 'array', 'min:1', 'max:500'],
            'installment_ids.*' => ['uuid', 'distinct'],
            'remittance_date' => ['required', 'date_format:Y-m-d'],
            'execution_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:remittance_date'],
            'advance_percentage' => ['nullable', 'numeric', 'min:1', 'max:100'],
            'bank_credit_line_id' => ['nullable', 'uuid', $this->inTenant('bank_credit_lines')],
            'grace_days' => ['nullable', 'integer', 'min:0', 'max:60'],
            'pain008_version' => ['nullable', Rule::in(['001.02', '001.08'])],
            'sia_code' => ['nullable', 'string', 'size:5', 'regex:/^[A-Z0-9]{5}$/'],
            'factor_name' => ['nullable', 'string', 'max:140'],
            'factor_iban' => ['nullable', 'string', 'max:34'],
        ];
    }

    public function toCommand(?string $userId): GenerateCollectionRemittanceFileCommand
    {
        $data = $this->validated();

        return new GenerateCollectionRemittanceFileCommand(
            bankAccountId: (string) $data['company_bank_account_id'],
            batchType: BatchType::from((string) $data['batch_type']),
            installmentIds: array_values($data['installment_ids']),
            remittanceDate: (string) $data['remittance_date'],
            executionDate: (string) $data['execution_date'],
            accountingMode: isset($data['accounting_mode']) ? AccountingMode::from((string) $data['accounting_mode']) : null,
            advancePercentage: isset($data['advance_percentage']) ? (string) $data['advance_percentage'] : null,
            creditLineId: $data['bank_credit_line_id'] ?? null,
            graceDays: (int) ($data['grace_days'] ?? 5),
            pain008Version: (string) ($data['pain008_version'] ?? '001.08'),
            siaCode: $data['sia_code'] ?? null,
            factorName: $data['factor_name'] ?? null,
            factorIban: $data['factor_iban'] ?? null,
            userId: $userId,
        );
    }
}
