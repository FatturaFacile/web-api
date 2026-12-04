<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * A consolidation journal as the engine proposes it: it always balances to zero.
 */
final readonly class JournalDraft
{
    /**
     * @param  list<JournalLineDraft>  $lines
     * @param  array<string, scalar>  $descriptionParams
     */
    public function __construct(
        public EliminationPhase $phase,
        public string $descriptionKey,
        public array $descriptionParams,
        public ?string $rationale,
        public ?string $nodeId,
        public array $lines,
    ) {}

    public function isBalanced(): bool
    {
        return Dec::isZero(Dec::sum(array_map(static fn (JournalLineDraft $line): string => $line->amount, $this->lines)));
    }

    public function isEmpty(): bool
    {
        foreach ($this->lines as $line) {
            if (! Dec::isZero($line->amount)) {
                return false;
            }
        }

        return true;
    }
}
