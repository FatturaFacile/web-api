<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

/**
 * The OSS / IOSS returns of the company, newest quarter first; one return with its lines when an id is given.
 */
final readonly class GetOssReturnsQuery
{
    public function __construct(public ?string $regimeType = null, public ?int $year = null, public ?string $returnId = null) {}
}
