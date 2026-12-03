<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class RejectMrnLotProposalRequest extends FormRequest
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
        return ['reason' => ['nullable', 'string', 'max:500']];
    }
}
