<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Update of the vendor rating profile: the weight of the four KPIs (they must add up to 100, which the service checks with
 * the thresholds order), the lower bounds of tiers A, B and C and the rolling window. Who may change it is decided by the
 * VendorRatingPolicy in the controller.
 */
final class VendorRatingProfileRequest extends FormRequest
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
            'weights' => ['required', 'array'],
            'weights.delivery' => ['required', 'numeric', 'between:0,100'],
            'weights.quality' => ['required', 'numeric', 'between:0,100'],
            'weights.price' => ['required', 'numeric', 'between:0,100'],
            'weights.compliance' => ['required', 'numeric', 'between:0,100'],
            'thresholds' => ['required', 'array'],
            'thresholds.a' => ['required', 'numeric', 'between:0,100'],
            'thresholds.b' => ['required', 'numeric', 'between:0,100'],
            'thresholds.c' => ['required', 'numeric', 'between:0,100'],
            'window_months' => ['sometimes', 'integer', 'between:1,60'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        return [
            'weights.required' => __('vendor_rating.validation.weights_required'),
            'weights.*.required' => __('vendor_rating.validation.weight_required'),
            'weights.*.numeric' => __('vendor_rating.validation.weight_numeric'),
            'weights.*.between' => __('vendor_rating.validation.weight_between'),
            'thresholds.required' => __('vendor_rating.validation.thresholds_required'),
            'thresholds.*.required' => __('vendor_rating.validation.threshold_required'),
            'thresholds.*.numeric' => __('vendor_rating.validation.threshold_numeric'),
            'thresholds.*.between' => __('vendor_rating.validation.threshold_between'),
            'window_months.integer' => __('vendor_rating.validation.window_integer'),
            'window_months.between' => __('vendor_rating.validation.window_between'),
        ];
    }
}
