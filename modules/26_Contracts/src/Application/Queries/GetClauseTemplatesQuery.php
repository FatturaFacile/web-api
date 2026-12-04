<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

final readonly class GetClauseTemplatesQuery
{
    public function __construct(
        public ?string $category = null,
        public ?string $governingLaw = null,
        public ?bool $isOnerousArt1341 = null,
        public ?string $search = null,
        public bool $activeOnly = true,
    ) {}
}
