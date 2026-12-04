<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Carbon\Carbon;
use Illuminate\Foundation\Http\FormRequest;
use Throwable;

/**
 * Query of the public bundle endpoint: the delta anchor (`since_version` or `since_timestamp`) and the metadata mode.
 */
final class BundleRequest extends FormRequest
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
            'since_version' => ['nullable', 'string', 'max:64'],
            'since_timestamp' => ['nullable', 'string', 'max:40'],
            'include_metadata' => ['sometimes', 'boolean'],
        ];
    }

    public function sinceVersion(): ?string
    {
        $version = $this->validated('since_version');

        return is_string($version) && $version !== '' ? trim($version, '"') : null;
    }

    /**
     * The delta anchor as a unix timestamp; accepts a unix time or an ISO 8601 date.
     */
    public function sinceTimestamp(): ?int
    {
        $value = $this->validated('since_timestamp');

        if (! is_string($value) || $value === '') {
            return null;
        }

        if (ctype_digit($value)) {
            return (int) $value;
        }

        try {
            return Carbon::parse($value)->getTimestamp();
        } catch (Throwable) {
            return null;
        }
    }

    public function includeMetadata(): bool
    {
        return $this->boolean('include_metadata');
    }
}
