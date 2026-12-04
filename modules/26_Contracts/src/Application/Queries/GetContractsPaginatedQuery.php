<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

final readonly class GetContractsPaginatedQuery
{
    public function __construct(
        public ?string $status = null,
        public ?string $category = null,
        public ?string $counterpartyType = null,
        public ?string $counterpartyId = null,
        public ?string $legalEntityId = null,
        public ?string $currency = null,
        public ?string $indexationRule = null,
        public ?string $governingLaw = null,
        public ?string $radarBucket = null,
        public ?int $deadlineWithinDays = null,
        public ?bool $requiresDoubleSignatureArt1341 = null,
        public ?string $search = null,
        public int $perPage = 25,
    ) {}
}
