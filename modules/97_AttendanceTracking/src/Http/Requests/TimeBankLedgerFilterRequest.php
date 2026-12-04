<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\TimeBankBucket;
use Modules\AttendanceTracking\Domain\Enums\TimeBankTransactionType;

/**
 * Query filters for the paginated hours bank ledger endpoint.
 */
final class TimeBankLedgerFilterRequest extends FormRequest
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
            'bucket' => ['nullable', Rule::enum(TimeBankBucket::class)],
            'type' => ['nullable', Rule::enum(TimeBankTransactionType::class)],
            'from' => ['nullable', 'date_format:Y-m-d'],
            'to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:from'],
            'per_page' => ['nullable', 'integer', 'between:1,100'],
        ];
    }
}
