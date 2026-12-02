<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\DTOs;

use Modules\PublicAdministration\Domain\Enums\IpaLookupStatus;
use Modules\PublicAdministration\Models\IpaOffice;

/**
 * The outcome of the verification of a Codice Univoco Ufficio: the status, the office when the registry knows it and where the answer came from
 * ("local" cache, "remote" service or "none").
 */
final readonly class IpaLookupResult
{
    public function __construct(
        public IpaLookupStatus $status,
        public ?IpaOffice $office = null,
        public string $source = 'none',
        public ?string $reason = null,
    ) {}

    public function isVerified(): bool
    {
        return $this->status === IpaLookupStatus::Verified;
    }
}
