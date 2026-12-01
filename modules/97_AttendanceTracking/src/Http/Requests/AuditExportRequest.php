<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Application\Services\AuditReportRenderer;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;

/**
 * The inspection audit export: the jurisdiction (SECO / ArG or LUL / D.Lgs. 66/2003), the range, the filters and the format.
 */
final class AuditExportRequest extends FormRequest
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
            'jurisdiction' => ['required', Rule::enum(Jurisdiction::class)],
            'from' => ['required', 'date_format:Y-m-d'],
            'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from'],
            'employee_id' => ['nullable', 'uuid'],
            'department_id' => ['nullable', 'uuid'],
            'format' => ['nullable', Rule::in(AuditReportRenderer::FORMATS)],
        ];
    }
}
