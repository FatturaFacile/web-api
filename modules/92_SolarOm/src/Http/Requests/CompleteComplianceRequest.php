<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

/**
 * Records the certificate / protocol of a fulfilled obligation.
 */
final class CompleteComplianceRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'completed_on' => ['required', 'date', 'before_or_equal:today'],
            'certificate_number' => ['required', 'string', 'max:120'],
            'assigned_technician' => ['nullable', 'string', 'max:160'],
            'work_order_id' => ['nullable', 'uuid', $this->existsInTenant('solar_work_orders')],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
