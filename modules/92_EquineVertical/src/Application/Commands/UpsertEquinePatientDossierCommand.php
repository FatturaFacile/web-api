<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Create (no id) or change an equine dossier: identification, passport, DPA status, silhouette, deadlines and feeding plan.
 */
final readonly class UpsertEquinePatientDossierCommand
{
    /**
     * @param  array<string, mixed>  $attributes  validated dossier fields (food_chain_status included on creation only)
     */
    public function __construct(
        public ?string $dossierId,
        public array $attributes,
        public ?string $userId = null,
    ) {}
}
