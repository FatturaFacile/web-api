<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Action on a schedule that takes no data (generate / recalculate the plan, activate a loan).
 */
final class ScheduleActionRequest extends FormRequest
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
        return [];
    }
}
