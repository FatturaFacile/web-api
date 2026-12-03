<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Validation\ValidationException;
use Modules\MultiBranch\Domain\Compliance\ComplianceStrategyResolver;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\SequencePatternRenderer;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

/**
 * Sectional document sequences of the branches: one numbering per branch, document type, fiscal year (and separate VAT activity in Italy).
 */
final class SequenceService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ComplianceStrategyResolver $strategies,
        private readonly BranchDictionary $dictionary,
        private readonly ActiveBranchContext $context,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SectionalDocumentSequence>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $visible = $this->context->branchIds();

        return SectionalDocumentSequence::query()
            ->with(['branch', 'vatActivity'])
            ->when($visible !== null, static fn (Builder $query) => $query->whereIn('branch_id', $visible))
            ->when(isset($filters['branch_id']), static fn (Builder $query) => $query->where('branch_id', $filters['branch_id']))
            ->when(isset($filters['document_type']), static fn (Builder $query) => $query->where('document_type', $filters['document_type']))
            ->when(isset($filters['fiscal_year']), static fn (Builder $query) => $query->where('fiscal_year', (int) $filters['fiscal_year']))
            ->orderByDesc('fiscal_year')
            ->orderBy('branch_id')
            ->orderBy('document_type')
            ->paginate($perPage);
    }

    public function find(string $id): SectionalDocumentSequence
    {
        $sequence = SectionalDocumentSequence::query()->with(['branch', 'vatActivity'])->find($id);

        if ($sequence === null || ! $this->context->canAccess((string) $sequence->branch_id)) {
            throw MultiBranchRuleViolation::because('sequence_not_found', [], 404);
        }

        return $sequence;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): SectionalDocumentSequence
    {
        $data = $this->normalize($data) + ['padding_length' => 4, 'strict_chronological_lock' => true];
        $this->assertValid($data, null);

        return SectionalDocumentSequence::create($data + ['tenant_id' => $this->tenantContext->getTenantId(), 'current_last_number' => 0])->load(['branch', 'vatActivity']);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): SectionalDocumentSequence
    {
        $sequence = $this->find($id);
        $data = $this->normalize($data);

        if ($sequence->current_last_number > 0) {
            foreach (['branch_id', 'document_type', 'fiscal_year', 'prefix_pattern', 'separate_vat_activity_art36_id'] as $locked) {
                if (array_key_exists($locked, $data) && (string) $data[$locked] !== (string) ($sequence->{$locked} instanceof \BackedEnum ? $sequence->{$locked}->value : $sequence->{$locked})) {
                    throw MultiBranchRuleViolation::because('sequence_in_use', ['field' => $locked], 409);
                }
            }
        }

        $merged = array_merge($sequence->attributesToArray(), $data);
        $this->assertValid($merged, $id);
        $sequence->update($data);

        return $sequence->refresh()->load(['branch', 'vatActivity']);
    }

    public function delete(string $id): void
    {
        $sequence = $this->find($id);

        if ($sequence->current_last_number > 0) {
            throw MultiBranchRuleViolation::because('sequence_in_use', ['field' => 'current_last_number'], 409);
        }

        $sequence->delete();
    }

    /**
     * Example numbers of a pattern: the next number of an existing sequence, or the first ones of a pattern that is not saved yet.
     *
     * @param  array<string, mixed>  $data
     * @return array{next_number: int, next_formatted: string, examples: list<string>}
     */
    public function preview(array $data): array
    {
        $branch = CompanyBranchLocation::query()->find((string) ($data['branch_id'] ?? '')) ?? throw MultiBranchRuleViolation::because('branch_not_found', [], 404);
        $activity = isset($data['separate_vat_activity_art36_id']) ? SeparateVatActivityArt36::query()->find($data['separate_vat_activity_art36_id']) : null;
        $year = (int) ($data['fiscal_year'] ?? date('Y'));
        $padding = (int) ($data['padding_length'] ?? 4);
        $next = (int) ($data['current_last_number'] ?? 0) + 1;
        $examples = [];

        foreach ([$next, $next + 1, $next + 2] as $number) {
            $examples[] = SequencePatternRenderer::render((string) $data['prefix_pattern'], $year, $branch->branch_code, $activity?->activity_code, $number, $padding);
        }

        return ['next_number' => $next, 'next_formatted' => $examples[0], 'examples' => $examples];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalize(array $data): array
    {
        if (array_key_exists('separate_vat_activity_art36_id', $data) && $data['separate_vat_activity_art36_id'] === '') {
            $data['separate_vat_activity_art36_id'] = null;
        }

        if (isset($data['sdi_series_code']) && is_string($data['sdi_series_code'])) {
            $data['sdi_series_code'] = strtoupper(trim($data['sdi_series_code'])) ?: null;
        }

        return $data;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertValid(array $data, ?string $ignoreId): void
    {
        $locale = auth()->user()->locale ?? app()->getLocale();
        $errors = [];
        $branch = CompanyBranchLocation::query()->find((string) ($data['branch_id'] ?? ''));

        if ($branch === null || ! $this->context->canAccess((string) $branch->id)) {
            throw MultiBranchRuleViolation::because('branch_not_found', [], 404);
        }

        $activity = ($data['separate_vat_activity_art36_id'] ?? null) === null ? null : SeparateVatActivityArt36::query()->find($data['separate_vat_activity_art36_id']);

        if (($data['separate_vat_activity_art36_id'] ?? null) !== null && $activity === null) {
            throw MultiBranchRuleViolation::because('art36_activity_not_found', [], 404);
        }

        $unknown = SequencePatternRenderer::unknownTokens((string) $data['prefix_pattern']);

        if ($unknown !== []) {
            $errors['prefix_pattern'][] = $this->dictionary->text($locale, 'BRANCH.ERR.pattern_token_unknown', ['tokens' => implode(', ', $unknown)]);
        } elseif (SequencePatternRenderer::usesActivity((string) $data['prefix_pattern']) && $activity === null) {
            $errors['prefix_pattern'][] = $this->dictionary->text($locale, 'BRANCH.ERR.pattern_activity_missing');
        }

        $taken = SectionalDocumentSequence::query()
            ->where('document_type', $data['document_type'] instanceof \BackedEnum ? $data['document_type']->value : $data['document_type'])
            ->where('fiscal_year', (int) $data['fiscal_year'])
            ->whereNotNull('sdi_series_code')
            ->when($ignoreId !== null, static fn (Builder $query) => $query->whereKeyNot($ignoreId))
            ->pluck('sdi_series_code')
            ->all();

        $strategy = $this->strategies->for(FiscalJurisdiction::fromCountry($this->tenantContext->getTenant()?->country));
        $documentType = $data['document_type'] instanceof \BackedEnum ? $data['document_type']->value : (string) $data['document_type'];
        $issues = $strategy->validateSequence(['document_type' => $documentType] + $data, $branch->attributesToArray(), $activity?->attributesToArray(), array_map('strval', $taken));

        foreach ($issues as $issue) {
            $errors[$issue['field']][] = $this->dictionary->text($locale, 'BRANCH.ERR.'.$issue['code']);
        }

        $duplicate = SectionalDocumentSequence::query()
            ->where('branch_id', $branch->id)
            ->where('document_type', $documentType)
            ->where('fiscal_year', (int) $data['fiscal_year'])
            ->where('prefix_pattern', $data['prefix_pattern'])
            ->when($ignoreId !== null, static fn (Builder $query) => $query->whereKeyNot($ignoreId))
            ->exists();

        if ($duplicate) {
            $errors['prefix_pattern'][] = $this->dictionary->text($locale, 'BRANCH.ERR.sequence_duplicate');
        }

        if (SequenceDocumentType::tryFrom($documentType) === null) {
            $errors['document_type'][] = $this->dictionary->text($locale, 'BRANCH.ERR.document_type_invalid');
        }

        if ($errors !== []) {
            throw ValidationException::withMessages($errors);
        }
    }
}
