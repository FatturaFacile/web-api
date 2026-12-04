<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Contracts;

use Modules\Platform\Localization\Customizer\Domain\Exceptions\FiscalAcknowledgementRequiredException;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\FiscalProtectedTranslationException;
use Modules\Platform\Localization\Customizer\Domain\ValueObjects\ProtectionDecision;

/**
 * Decides whether a tenant may customise a text: legally mandatory strings of official prints and XML are protected.
 */
interface ITranslationProtectionStrategy
{
    public function decide(string $key): ProtectionDecision;

    /**
     * @param  list<string>  $keys
     * @return array<string, ProtectionDecision> a decision for every requested key
     */
    public function decideMany(array $keys): array;

    /**
     * Every protected key of the system dictionary.
     *
     * @return array<string, ProtectionDecision>
     */
    public function allProtected(): array;

    /**
     * @throws FiscalProtectedTranslationException when the key is a HARD_BLOCK text
     * @throws FiscalAcknowledgementRequiredException when the key is a WARN_UI_ONLY label and the warning was not acknowledged
     */
    public function assertCustomisable(string $key, bool $acknowledgedFiscalWarning): ProtectionDecision;
}
