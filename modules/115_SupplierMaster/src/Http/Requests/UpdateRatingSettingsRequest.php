<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Rating weights (sum 100 is enforced by the service), minimum score, tiers, block policy and certification alert days.
 */
final class UpdateRatingSettingsRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user()?->can('supplier-master.configure') === true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $mode = Rule::in(['off', 'warn', 'block']);

        return [
            'weight_otif' => ['required', 'integer', 'min:0', 'max:100'],
            'weight_quality' => ['required', 'integer', 'min:0', 'max:100'],
            'weight_price' => ['required', 'integer', 'min:0', 'max:100'],
            'weight_compliance' => ['required', 'integer', 'min:0', 'max:100'],
            'minimum_score' => ['required', 'numeric', 'min:0', 'max:100'],
            'tier_a_threshold' => ['required', 'integer', 'min:1', 'max:100'],
            'tier_b_threshold' => ['required', 'integer', 'min:1', 'max:100'],
            'tier_c_threshold' => ['required', 'integer', 'min:1', 'max:100'],
            'block_mode_create' => ['required', $mode],
            'block_mode_approve' => ['required', $mode],
            'block_mode_issue' => ['required', $mode],
            'block_mode_payment' => ['sometimes', $mode],
            'block_on_certifications' => ['required', 'boolean'],
            'block_on_rating' => ['required', 'boolean'],
            'block_on_status' => ['required', 'boolean'],
            'alert_days' => ['required', 'array', 'min:1', 'max:10'],
            'alert_days.*' => ['integer', 'min:0', 'max:365'],
            'otif_tolerance_days' => ['required', 'integer', 'min:0', 'max:60'],
            'otif_tolerance_percent' => ['required', 'numeric', 'min:0', 'max:50'],
            'evaluation_months' => ['required', 'integer', 'min:1', 'max:60'],
        ];
    }
}
