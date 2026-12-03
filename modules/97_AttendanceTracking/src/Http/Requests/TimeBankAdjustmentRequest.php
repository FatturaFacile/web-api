<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\TimeBankBucket;
use Modules\AttendanceTracking\Domain\Enums\TimeBankTransactionType;

/**
 * Manual adjustment against an employee's hours bank ledger (accrual, usage, payout, manual adjustment, monthly close).
 */
final class TimeBankAdjustmentRequest extends FormRequest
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
            'bucket' => ['sometimes', Rule::enum(TimeBankBucket::class)],
            'type' => ['sometimes', Rule::in([
                TimeBankTransactionType::Accrual->value,
                TimeBankTransactionType::Usage->value,
                TimeBankTransactionType::PayrollPayout->value,
                TimeBankTransactionType::ManualAdjustment->value,
                TimeBankTransactionType::MonthlyClose->value,
            ])],
            'minutes_delta' => ['required', 'integer', 'not_in:0', 'between:-60000,60000'],
            'entry_date' => ['sometimes', 'date_format:Y-m-d'],
            'reason' => ['required', 'string', 'max:60'],
            'notes' => ['nullable', 'string', 'max:1000'],
            'reference_type' => ['nullable', 'string', 'max:60'],
            'reference_id' => ['nullable', 'uuid'],
        ];
    }
}
