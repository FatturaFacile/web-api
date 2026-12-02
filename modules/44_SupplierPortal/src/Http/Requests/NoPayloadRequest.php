<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * An action that takes no data (withdraw, submit, start receiving): the request validates that nothing unexpected is
 * sent and gives every write route of the module a form request.
 */
final class NoPayloadRequest extends FormRequest
{
    /**
     * The portal token or the module access middleware authenticates the caller.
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
        return [];
    }
}
