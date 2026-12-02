<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * An action that takes no input (activate, publish, approve, reject, scan, snapshot).
 */
final class ActionRequest extends FormRequest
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
        return [];
    }
}
