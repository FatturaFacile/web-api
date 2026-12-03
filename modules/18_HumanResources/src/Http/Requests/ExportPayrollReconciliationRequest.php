<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\HumanResources\Services\Reconciliation\ReconciliationExporter;

/**
 * The export of a locked payroll month: the format and, optionally, the jurisdiction of the employees included.
 */
final class ExportPayrollReconciliationRequest extends PayrollReconciliationRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
            'format' => ['required', 'string', Rule::in(ReconciliationExporter::Formats)],
            'jurisdiction' => ['sometimes', 'nullable', Rule::in(['CH', 'IT', 'all'])],
        ];
    }
}
