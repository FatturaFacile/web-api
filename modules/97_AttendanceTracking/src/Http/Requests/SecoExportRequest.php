<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Application\Services\AuditReportRenderer;

/**
 * Query parameters for the Switzerland SECO / OLL 1 full inspection audit export.
 */
final class SecoExportRequest extends FormRequest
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
            'from' => ['required', 'date_format:Y-m-d'],
            'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from'],
            'format' => ['sometimes', Rule::in(AuditReportRenderer::FORMATS)],
            'employee_id' => ['nullable', 'uuid'],
            'department_id' => ['nullable', 'uuid'],
        ];
    }
}
