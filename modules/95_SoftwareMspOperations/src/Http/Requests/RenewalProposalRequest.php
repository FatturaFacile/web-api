<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Generation of the renewal quote of a contract.
 */
final class RenewalProposalRequest extends FormRequest
{
    use MspRules;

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
            'pack_hours' => ['nullable', 'numeric', 'gt:0', 'max:100000'],
            'unit_price' => ['nullable', 'numeric', 'gt:0', 'max:100000'],
        ];
    }
}
