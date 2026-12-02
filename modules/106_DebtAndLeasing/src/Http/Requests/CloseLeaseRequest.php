<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;

/**
 * Redemption, termination or expiry of a lease contract.
 */
final class CloseLeaseRequest extends FormRequest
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
            'status' => ['required', Rule::in([LeasingStatus::REDEEMED->value, LeasingStatus::TERMINATED->value, LeasingStatus::EXPIRED->value])],
        ];
    }
}
