<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests;

/**
 * Locking a payroll month: the optional acknowledged override of blocking anomalies. The reason is required (and long
 * enough) only when blocking anomalies remain, which the service decides.
 */
final class LockPayrollReconciliationRequest extends PayrollReconciliationRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
            'acknowledge_blocking_anomalies' => ['sometimes', 'boolean'],
            'override_reason' => ['sometimes', 'nullable', 'string', 'max:1000'],
            'transfer_to_payroll' => ['sometimes', 'boolean'],
        ];
    }
}
