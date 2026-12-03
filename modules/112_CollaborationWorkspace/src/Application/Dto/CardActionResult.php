<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

use Modules\CollaborationWorkspace\Domain\Enums\CardState;

/**
 * The outcome of a click on an approval card: what happened, the localised sentence to show the person and, when the card changed, its new content.
 */
final readonly class CardActionResult
{
    public const string Processed = 'processed';

    public const string AlreadyActioned = 'already_actioned';

    public const string IdentityNotLinked = 'identity_not_linked';

    public const string NotAllowed = 'not_allowed';

    public const string NotFound = 'not_found';

    /**
     * @param  array<string, mixed>|null  $cardPayload  the replacement of the card, in the format of the platform
     */
    public function __construct(
        public string $status,
        public string $message,
        public ?CardState $state = null,
        public ?array $cardPayload = null,
        public ?string $deliveryId = null,
    ) {}

    public function isProcessed(): bool
    {
        return $this->status === self::Processed;
    }
}
