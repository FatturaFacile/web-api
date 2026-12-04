<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;

final class KioskCheckInRequest extends FormRequest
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
            'qr_code' => ['nullable', 'string', 'max:80', 'required_without:reference'],
            'reference' => ['nullable', 'string', 'max:20', 'required_without:qr_code'],
            'plate' => ['nullable', 'string', 'max:20', 'required_with:reference'],
            'locale' => ['required', Rule::in(DriverLanguage::values())],
            'safety_rules_version' => ['required', 'string', 'max:40'],
            'signature_data' => ['required', 'string', 'max:400000'],
            'ppe' => ['required', 'array'],
            'ppe.hi_vis_vest' => ['required', 'boolean'],
            'ppe.safety_shoes' => ['required', 'boolean'],
            'ppe.helmet' => ['required', 'boolean'],
            'kiosk_id' => ['nullable', 'string', 'max:60'],
        ];
    }
}
