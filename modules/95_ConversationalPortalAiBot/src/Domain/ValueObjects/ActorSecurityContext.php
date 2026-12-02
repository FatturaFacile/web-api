<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\ValueObjects;

use InvalidArgumentException;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;

/**
 * Immutable security context of one conversation turn. It is resolved exclusively from the verified portal session (customer), the supplier portal token
 * (supplier) or the public key of the widget (guest) and is injected into every tool by the backend: no value of it ever comes from the model or from the
 * client payload, so a tool can only read the data of the authenticated account.
 */
final readonly class ActorSecurityContext
{
    public function __construct(
        public string $tenantId,
        public ?string $accountId,
        public PartyRole $partyRole,
        public ?string $userId,
        public string $locale,
    ) {
        if ($partyRole !== PartyRole::Guest && ($accountId === null || $accountId === '')) {
            throw new InvalidArgumentException('An authenticated party role requires an account id.');
        }

        if ($partyRole === PartyRole::Guest && $accountId !== null) {
            throw new InvalidArgumentException('A guest is never bound to an account.');
        }
    }

    public function isAuthenticated(): bool
    {
        return $this->partyRole !== PartyRole::Guest;
    }

    public function withLocale(string $locale): self
    {
        return new self($this->tenantId, $this->accountId, $this->partyRole, $this->userId, $locale);
    }
}
