<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * A user finishes the link of the personal Teams, Slack or Google account with the code and the state of the provider.
 */
final class LinkIdentityRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'platform' => ['required', 'string', Rule::in(['teams', 'slack', 'google', ...array_map(static fn (PlatformType $platform): string => $platform->value, PlatformType::cases())])],
            'code' => ['required', 'string', 'max:4096'],
            'state' => ['required', 'string', 'max:255'],
        ];
    }
}
