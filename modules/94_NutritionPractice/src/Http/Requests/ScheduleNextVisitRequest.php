<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The next appointment the reminders aim at.
 */
final class ScheduleNextVisitRequest extends FormRequest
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
        return ['next_recommended_visit_date' => ['required', 'date', 'after_or_equal:today']];
    }
}
