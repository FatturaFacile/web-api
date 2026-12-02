<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class DraftContractFromTemplateCommand
{
    /**
     * @param  list<string>  $clauseTemplateIds
     * @param  list<array{clause_code?: string, category: string, title: string, body: string, is_onerous_art_1341?: bool}>  $customClauses
     * @param  array<string, mixed>|null  $metadata
     */
    public function __construct(
        public string $tenantId,
        public ?string $legalEntityId,
        public ?string $contractNumber,
        public string $title,
        public ?string $description,
        public string $counterpartyType,
        public ?string $counterpartyId,
        public ?string $counterpartyName,
        public string $category,
        public string $effectiveDate,
        public ?string $initialEndDate,
        public string $renewalType,
        public ?int $renewalTermMonths,
        public int $terminationNoticeDays,
        public string $totalContractValue,
        public string $currency,
        public string $indexationRule,
        public ?string $indexationPercentage,
        public ?string $nextIndexationDate,
        public string $governingLaw,
        public ?string $ownerUserId,
        public bool $requiresDoubleSignatureArt1341 = false,
        public array $clauseTemplateIds = [],
        public array $customClauses = [],
        public ?array $metadata = null,
        public ?string $actorUserId = null,
        public string $locale = 'en',
    ) {}
}
