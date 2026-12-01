<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Pre-enroll a student (POST) or change the personal and tax data of a career (PUT).
 */
final class SaveCareerRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'first_name' => [$required, 'string', 'max:100'],
            'last_name' => [$required, 'string', 'max:100'],
            'birth_date' => ['nullable', 'date_format:Y-m-d', 'before:today'],
            'fiscal_code' => ['nullable', 'string', 'max:20'],
            'email' => ['nullable', 'email', 'max:190'],
            'degree_program_id' => [$required, 'uuid'],
            'cohort_year' => [$required, 'integer', 'between:1990,2100'],
            'admission_score' => ['nullable', 'numeric', 'between:0,1000'],
            'tax_domicile_country' => ['sometimes', 'string', 'size:2'],
            'swiss_canton_of_origin' => ['nullable', 'string', 'size:2'],
            'isee_u_value' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'isee_u_protocol_inps' => ['nullable', 'string', 'max:40'],
            'sius_federal_id_ch' => ['nullable', 'string', 'max:30'],
            'contact_id' => ['nullable', 'uuid'],
            'user_id' => ['nullable', 'uuid'],
        ];
    }
}
