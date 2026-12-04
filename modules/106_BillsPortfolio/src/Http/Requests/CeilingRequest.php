<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The castelletto ceiling for discount and SBF of a bank account.
 */
final class CeilingRequest extends FormRequest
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
        return ['fido_castelletto_sbf_sconto' => ['required', 'numeric', 'min:0', 'max:9999999999']];
    }
}
