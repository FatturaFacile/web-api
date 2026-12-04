<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Decision of a buyer on a record of a supplier (counter-proposal, profile change): the note is optional for an approval
 * and required for a refusal (the route decides through `reject`).
 */
final class PortalDecisionRequest extends FormRequest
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
        return ['note' => [$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']];
    }
}
