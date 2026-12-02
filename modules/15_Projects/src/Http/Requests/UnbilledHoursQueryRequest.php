<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;

/**
 * Filters of the billing queue: one project and a cut-off date.
 */
final class UnbilledHoursQueryRequest extends FormRequest
{
    use TenantScopedRules;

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
            'project_id' => ['nullable', 'uuid', $this->tenantOwns('projects')],
            'up_to' => ['nullable', 'date_format:Y-m-d'],
        ];
    }
}
