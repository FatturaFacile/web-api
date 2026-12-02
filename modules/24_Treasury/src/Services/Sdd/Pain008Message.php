<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use Carbon\CarbonImmutable;

/**
 * A pain.008.001.02 collection file for one scheme (CORE or B2B) and one requested collection date. The transactions are
 * grouped into payment information blocks by sequence type when the file is built.
 */
final readonly class Pain008Message
{
    /**
     * @param  list<Pain008Transaction>  $transactions
     * @param  string|null  $cuc  CBI identifier of the initiating party (Codice Unico CBI)
     */
    public function __construct(
        public string $messageId,
        public CarbonImmutable $createdAt,
        public string $scheme,
        public CarbonImmutable $collectionDate,
        public string $creditorName,
        public string $creditorIban,
        public string $creditorIdentifier,
        public array $transactions,
        public string $currency = 'EUR',
        public ?string $creditorBic = null,
        public ?string $cuc = null,
    ) {}
}
