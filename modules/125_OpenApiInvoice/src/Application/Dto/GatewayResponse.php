<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Dto;

/**
 * Immutable result of one successful call of the API: the `{data, success, message, error}` envelope, or a raw document
 * (XML / PDF) when one was asked for.
 */
final readonly class GatewayResponse
{
    /**
     * @param  array<array-key, mixed>  $data  the `data` member of the envelope (an object or a list)
     * @param  array<array-key, mixed>  $body  the whole decoded JSON body
     */
    public function __construct(
        public int $status,
        public string $message,
        public array $data,
        public array $body,
        public ?string $rawBody = null,
        public ?string $contentType = null,
        public ?string $eventId = null,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function record(): array
    {
        return array_is_list($this->data) ? [] : $this->data;
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function records(): array
    {
        if (! array_is_list($this->data)) {
            return [];
        }

        return array_values(array_filter($this->data, 'is_array'));
    }

    public function isDocument(): bool
    {
        return $this->rawBody !== null;
    }
}
