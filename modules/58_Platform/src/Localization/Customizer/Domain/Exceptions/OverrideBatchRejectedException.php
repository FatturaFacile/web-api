<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Exceptions;

use DomainException;

/**
 * At least one override of a batch was refused: nothing of the batch is saved.
 */
final class OverrideBatchRejectedException extends DomainException
{
    /**
     * @param  list<array<string, mixed>>  $rejected  the verdicts (OverrideVerdict::toArray) of the refused overrides
     */
    public function __construct(public readonly array $rejected)
    {
        parent::__construct(sprintf('%d override(s) were rejected; nothing was saved.', count($rejected)));
    }

    /**
     * Whether every refusal is a fiscal protection (HARD_BLOCK), so the API answers 403 instead of 422.
     */
    public function isFiscalBlock(): bool
    {
        return $this->rejected !== [] && array_reduce($this->rejected, static fn (bool $all, array $row): bool => $all && $row['reason'] === 'fiscal_protected', true);
    }
}
