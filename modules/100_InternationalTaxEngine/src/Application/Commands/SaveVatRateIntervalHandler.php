<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Models\VatCode;
use Modules\InternationalTaxEngine\Models\VatCodeTranslation;
use Modules\InternationalTaxEngine\Models\VatRateInterval;

/**
 * Adds or changes a rate interval. Intervals of one code never overlap: with "close previous" the interval that is still open when the new one starts is
 * ended the day before (the usual way a statutory rate change is entered). The global reference rows are read-only: the first change of a global code
 * copies the code, its translations and its intervals into the company, and the copy overrides the global code for that company only.
 */
final readonly class SaveVatRateIntervalHandler
{
    public function __construct(private TenantContext $tenantContext) {}

    public function handle(SaveVatRateIntervalCommand $command): VatCode
    {
        $this->validate($command);

        return DB::transaction(function () use ($command): VatCode {
            $code = VatCode::query()->find($command->vatCodeId) ?? throw TaxEngineException::because('vat_code_not_found', [], 404);
            $intervalId = $command->intervalId;

            if ($code->tenant_id === null) {
                [$code, $map] = $this->fork($code, $command->actorUserId);
                $intervalId = $intervalId === null ? null : ($map[$intervalId] ?? null);
            }

            $this->makeRoom($code, $command, $intervalId);

            $attributes = [
                'valid_from_date' => $command->validFromDate,
                'valid_to_date' => $command->validToDate,
                'percentage_rate' => $command->percentageRate,
                'estv_form_code_ch' => $command->estvFormCodeCh,
                'sdi_natura_code_it' => $command->sdiNaturaCodeIt,
            ];

            if ($intervalId !== null) {
                $interval = VatRateInterval::query()->where('vat_code_id', $code->id)->find($intervalId) ?? throw TaxEngineException::because('interval_not_found', [], 404);
                $interval->forceFill($attributes)->save();
            } else {
                VatRateInterval::create($attributes + ['vat_code_id' => $code->id, 'tenant_id' => $this->tenantContext->getTenantId(), 'created_by' => $command->actorUserId]);
            }

            return $code->load(['intervals', 'translations']);
        });
    }

    private function validate(SaveVatRateIntervalCommand $command): void
    {
        $from = CarbonImmutable::parse($command->validFromDate);

        if ($command->validToDate !== null && CarbonImmutable::parse($command->validToDate)->lessThan($from)) {
            throw TaxEngineException::because('invalid_period', ['from' => $command->validFromDate, 'to' => $command->validToDate]);
        }

        if (! is_numeric($command->percentageRate) || (float) $command->percentageRate < 0 || (float) $command->percentageRate > 100) {
            throw TaxEngineException::because('invalid_rate', ['value' => $command->percentageRate]);
        }
    }

    /**
     * Checks the new interval against its siblings; ends the open predecessor when asked to.
     */
    private function makeRoom(VatCode $code, SaveVatRateIntervalCommand $command, ?string $intervalId): void
    {
        $from = $command->validFromDate;
        $to = $command->validToDate;

        $siblings = VatRateInterval::query()->where('vat_code_id', $code->id)->when($intervalId !== null, static fn ($query) => $query->where('id', '!=', $intervalId))->get();

        foreach ($siblings as $sibling) {
            $siblingFrom = $sibling->valid_from_date->toDateString();
            $siblingTo = $sibling->valid_to_date?->toDateString();

            $overlaps = ($to === null || $siblingFrom <= $to) && ($siblingTo === null || $from <= $siblingTo);

            if (! $overlaps) {
                continue;
            }

            if ($command->closePrevious && $siblingFrom < $from) {
                $sibling->forceFill(['valid_to_date' => CarbonImmutable::parse($from)->subDay()->toDateString()])->save();

                continue;
            }

            throw TaxEngineException::because('interval_overlap', ['from' => $siblingFrom, 'to' => $siblingTo ?? '-']);
        }
    }

    /**
     * Copies a global code into the company.
     *
     * @return array{0: VatCode, 1: array<string, string>} the copy and the map of old to new interval ids
     */
    private function fork(VatCode $global, ?string $actor): array
    {
        $tenantId = $this->tenantContext->getTenantId();

        $copy = VatCode::create([
            'tenant_id' => $tenantId,
            'code' => $global->code,
            'country_jurisdiction' => $global->country_jurisdiction,
            'tax_category' => $global->tax_category->value,
            'sort_order' => $global->sort_order,
            'is_active' => $global->is_active,
            'created_by' => $actor,
        ]);

        foreach ($global->translations as $translation) {
            VatCodeTranslation::create([
                'tenant_id' => $tenantId,
                'vat_code_id' => $copy->id,
                'locale' => $translation->locale,
                'name' => $translation->name,
                'description' => $translation->description,
                'mandatory_invoice_legal_wording' => $translation->mandatory_invoice_legal_wording,
                'created_by' => $actor,
            ]);
        }

        $map = [];

        foreach ($global->intervals as $interval) {
            $clone = VatRateInterval::create([
                'tenant_id' => $tenantId,
                'vat_code_id' => $copy->id,
                'valid_from_date' => $interval->valid_from_date->toDateString(),
                'valid_to_date' => $interval->valid_to_date?->toDateString(),
                'percentage_rate' => $interval->percentage_rate,
                'estv_form_code_ch' => $interval->estv_form_code_ch,
                'sdi_natura_code_it' => $interval->sdi_natura_code_it,
                'created_by' => $actor,
            ]);
            $map[(string) $interval->id] = (string) $clone->id;
        }

        return [$copy, $map];
    }
}
