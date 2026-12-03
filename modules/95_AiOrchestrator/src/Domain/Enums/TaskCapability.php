<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Enums;

/**
 * What an ERP module asks an AI model to do. Every capability is routed on its own, so a tenant can read invoices with a
 * vision model in the cloud and answer the copilot with a model on its own server.
 */
enum TaskCapability: string
{
    case ChatCopilot = 'ChatCopilot';
    case DocumentVisionOcr = 'DocumentVisionOcr';
    case TextEmbeddingsRag = 'TextEmbeddingsRag';
    case CodeAndFormulaGeneration = 'CodeAndFormulaGeneration';
    case AnomalyClassification = 'AnomalyClassification';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function needsVision(): bool
    {
        return $this === self::DocumentVisionOcr;
    }

    public function isEmbedding(): bool
    {
        return $this === self::TextEmbeddingsRag;
    }
}
