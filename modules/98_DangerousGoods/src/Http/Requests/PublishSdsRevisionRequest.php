<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Publish a draft revision: the caller confirms the dispatch to the customers of the last twelve months.
 */
final class PublishSdsRevisionRequest extends FormRequest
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
            'confirm' => ['required', 'accepted'],
        ];
    }
}
