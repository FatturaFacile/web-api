<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class GenerateLabelRequest extends FormRequest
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
        return ['carrier_code' => ['required', Rule::in(['swiss_post', 'dhl', 'brt', 'gls'])]];
    }
}
