<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class UpdateContractAgreementCommand
{
    /**
     * @param  array<string, mixed>  $attributes
     * @param  list<array{clause_template_id?: ?string, clause_code: string, category: string, title: string, body: string, is_onerous_art_1341?: bool, is_custom_override?: bool}>|null  $clauses
     */
    public function __construct(
        public string $contractId,
        public array $attributes,
        public ?array $clauses = null,
        public ?string $changeSummary = null,
        public ?string $actorUserId = null,
    ) {}
}
