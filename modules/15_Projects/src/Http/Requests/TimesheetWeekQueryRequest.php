<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;
use Modules\Projects\Http\Requests\Concerns\ValidatesIsoWeek;

/**
 * Query of the weekly grid: the week and, for managers, another employee.
 */
final class TimesheetWeekQueryRequest extends FormRequest
{
    use TenantScopedRules;
    use ValidatesIsoWeek;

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
            'week' => ['required', 'string', $this->isoWeekRule()],
            'employee_id' => ['nullable', 'uuid', $this->tenantMember()],
        ];
    }
}
