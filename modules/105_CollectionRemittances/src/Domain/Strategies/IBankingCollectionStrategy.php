<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Strategies;

use Modules\CollectionRemittances\Domain\Data\GeneratedArtifact;
use Modules\CollectionRemittances\Domain\Data\ParsedReturn;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\BatchType;

/**
 * A national banking standard for collections: which batch types it serves, the checks every receivable must pass, the files it produces and
 * the bank return formats it reads.
 */
interface IBankingCollectionStrategy
{
    /** Country of the company the strategy serves (ISO 3166-1 alpha-2). */
    public function country(): string;

    public function supports(BatchType $type): bool;

    /**
     * Error codes of a receivable that cannot go into a batch of the type (empty when it can).
     *
     * @return list<string>
     */
    public function lineErrors(BatchType $type, RemittanceLine $line): array;

    /**
     * The files of the batch; the first one is the file sent to the bank.
     *
     * @param  list<RemittanceLine>  $lines
     * @return non-empty-list<GeneratedArtifact>
     */
    public function generate(RemittanceContext $context, array $lines): array;

    /**
     * Return formats the strategy reads (`cbi`, `lsv`, `camt054`, `pain002`).
     *
     * @return list<string>
     */
    public function returnFormats(): array;

    /**
     * @return list<ParsedReturn>
     */
    public function parseReturns(string $format, string $content): array;
}
