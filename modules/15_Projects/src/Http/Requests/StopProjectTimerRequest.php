<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use OpenApi\Attributes as OA;

/**
 * Stops the timer of the caller; the note replaces the one stated at the start.
 */
#[OA\Schema(schema: 'ProjectsStopProjectTimerRequest', properties: [new OA\Property(property: 'description', type: 'string', maxLength: 2000, nullable: true)])]
final class StopProjectTimerRequest extends FormRequest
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
        return ['description' => ['nullable', 'string', 'max:2000']];
    }
}
