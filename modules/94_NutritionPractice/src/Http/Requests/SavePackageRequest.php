<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Domain\Enums\ReminderChannel;

/**
 * Create a care package (first visit + N follow-ups) or change its commercial and reminder settings.
 */
final class SavePackageRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'name' => [$required, 'string', 'max:160'],
            'follow_up_visits_included' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'integer', 'min:0', 'max:60'],
            'total_price' => [$required, 'numeric', 'min:0', 'max:1000000'],
            'currency' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', Rule::in(['EUR', 'CHF'])],
            'validity_expires_at' => ['nullable', 'date'],
            'follow_up_interval_days' => ['nullable', 'integer', 'min:1', 'max:365'],
            'next_recommended_visit_date' => ['nullable', 'date'],
            'reminder_channel' => ['nullable', Rule::enum(ReminderChannel::class)],
            'reminder_days_before' => ['nullable', 'integer', 'min:0', 'max:30'],
        ];
    }
}
