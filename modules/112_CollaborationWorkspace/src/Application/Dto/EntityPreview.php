<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * The preview of an ERP record a chat user is allowed to see.
 */
final readonly class EntityPreview
{
    /**
     * @param  array<string, string>  $labels  localised captions: party, amount, status, open
     */
    public function __construct(
        public string $typeLabel,
        public string $title,
        public ?string $party,
        public ?string $amount,
        public ?string $status,
        public string $url,
        public array $labels,
    ) {}
}
