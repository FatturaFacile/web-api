<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * The FatturaFacile features that go through the AI gateway.
 */
enum FeatureCode: string
{
    use HasValues;

    case OCR = 'ocr';
    case COPILOT = 'copilot';
    case EMAIL_DRAFTING = 'email_drafting';
    case RAG = 'rag';
    case ACCOUNTING_ASSISTANT = 'accounting_assistant';

    /**
     * Feature codes of a budget: a feature or all of them.
     *
     * @return list<string>
     */
    public static function budgetValues(): array
    {
        return [...self::values(), 'all'];
    }
}
