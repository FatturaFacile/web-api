<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

use Carbon\CarbonImmutable;

final readonly class GetUpcomingCancellationNoticeDeadlinesQuery
{
    public function __construct(
        public ?CarbonImmutable $asOf = null,
        public ?string $legalEntityId = null,
    ) {}
}
