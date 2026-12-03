<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Contracts;

use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\ValueObjects\AiOrchestrationResult;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;

/**
 * Single entry point of the ERP modules (OCR, anti-fraud, forecasting, copilot, translations, template generation) to any AI
 * model. The module names a capability; the routing policy of the company decides vendor, model, residency, budget and failover.
 */
interface IUnifiedAiOrchestrator
{
    /**
     * Text generation or chat for ChatCopilot, CodeAndFormulaGeneration and AnomalyClassification.
     */
    public function generateText(string $tenantId, ?string $userId, TaskCapability $capability, AiPrompt $prompt): AiOrchestrationResult;

    /**
     * Reads the images of the prompt (DocumentVisionOcr).
     */
    public function analyzeVisionDocument(string $tenantId, ?string $userId, AiPrompt $prompt): AiOrchestrationResult;

    /**
     * @param  list<string>  $texts
     */
    public function generateEmbeddings(string $tenantId, ?string $userId, array $texts): AiOrchestrationResult;

    /**
     * The answer in chunks. The provider is called once (not token by token) and the answer is complete, restored and recorded before
     * the first chunk is yielded, so the guardrail never has to restore a placeholder split across two chunks and the budget guard
     * sees the whole cost.
     *
     * @return iterable<string>
     */
    public function streamChat(string $tenantId, ?string $userId, TaskCapability $capability, AiPrompt $prompt): iterable;
}
