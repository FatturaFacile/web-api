<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Arr;

/**
 * Base of the requests of the module. Authorisation is the module access middleware plus the Gate check of the controller;
 * the rules validate the fields the API requires and the payload keeps the structure the API documents (nested objects pass whole).
 */
abstract class OpenApiInvoiceRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * The validated input restricted to the given top level keys, with the nested structure intact.
     *
     * @param  list<string>  $keys
     * @return array<string, mixed>
     */
    public function payload(array $keys): array
    {
        return Arr::only($this->input(), $keys);
    }
}
