<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Contracts;

use Modules\AiOrchestrator\Domain\Services\PiiRedactionVault;

/**
 * Reversible anonymisation of the text that leaves for a cloud model (Swiss nLPD art. 16, GDPR): sensitive values become
 * placeholders such as [AHV_01], and the answer of the model is brought back to the original values for the authorised caller.
 */
interface IAiPrivacyGuardrailMiddleware
{
    /**
     * @param  list<array{type: string, value: string}>  $entities  names and addresses known to be personal (PERSON, COMPANY, ADDRESS)
     */
    public function redact(string $text, PiiRedactionVault $vault, array $entities = []): string;

    public function rehydrate(string $text, PiiRedactionVault $vault): string;
}
