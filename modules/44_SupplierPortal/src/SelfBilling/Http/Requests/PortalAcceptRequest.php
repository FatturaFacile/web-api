<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The supplier accepts the self-billing procedure on its portal: the explicit confirmation is the acceptance.
 */
final class PortalAcceptRequest extends FormRequest
{
    /**
     * The personal token of the supplier portal authenticates the request.
     */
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
            'accepted' => ['required', 'accepted'],
        ];
    }
}
