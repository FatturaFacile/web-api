<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Validators;

use Modules\AiOrchestrator\Application\Commands\UpsertEntityRagEmbeddingCommand;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;

/**
 * A record is identified by a type and an id; the required permission, when given, is a dotted name such as invoices.view.
 */
final class UpsertEntityRagEmbeddingValidator
{
    public function validate(UpsertEntityRagEmbeddingCommand $command): void
    {
        if (preg_match('/^[A-Za-z][A-Za-z0-9_.\-]{0,79}$/', $command->sourceEntityType) !== 1 || trim($command->sourceEntityId) === '' || strlen($command->sourceEntityId) > 64) {
            throw AiOrchestratorException::because('rag_entity_invalid');
        }

        if ($command->requiredRbacPermission !== null && preg_match('/^[A-Za-z][A-Za-z0-9_.\-*]{0,119}$/', $command->requiredRbacPermission) !== 1) {
            throw AiOrchestratorException::because('rag_permission_invalid');
        }
    }
}
