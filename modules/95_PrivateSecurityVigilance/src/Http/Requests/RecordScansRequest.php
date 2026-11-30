<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Record one NFC checkpoint scan or a batch synced from an offline terminal.
 */
final class RecordScansRequest extends FormRequest
{
    use PrivateSecurityRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * A single live scan sent as a flat body is the same as a batch of one.
     */
    protected function prepareForValidation(): void
    {
        if (! $this->has('scans') && $this->has('guard_shift_schedule_id')) {
            $this->merge(['scans' => [$this->only(['guard_shift_schedule_id', 'scanned_nfc_uid', 'qr_code', 'scanned_at', 'latitude', 'longitude', 'client_reference', 'anomaly_notes', 'photo_evidence_path'])]]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'scans' => ['required', 'array', 'min:1', 'max:500'],
            'scans.*.guard_shift_schedule_id' => ['required', 'uuid', $this->inTenant('psv_guard_shift_schedules')],
            'scans.*.scanned_nfc_uid' => ['required_without:scans.*.qr_code', 'nullable', 'string', 'max:60'],
            'scans.*.qr_code' => ['nullable', 'string', 'max:60'],
            'scans.*.scanned_at' => ['required', 'date'],
            'scans.*.latitude' => ['nullable', 'numeric', 'between:-90,90'],
            'scans.*.longitude' => ['nullable', 'numeric', 'between:-180,180'],
            'scans.*.client_reference' => ['nullable', 'string', 'max:80'],
            'scans.*.anomaly_notes' => ['nullable', 'string', 'max:2000'],
            'scans.*.photo_evidence_path' => ['nullable', 'string', 'max:255'],
        ];
    }
}
