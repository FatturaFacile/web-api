<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests\Concerns;

use Illuminate\Validation\Rule;
use Modules\PublicAdministration\Domain\Enums\CigExemptionReason;
use Modules\PublicAdministration\Domain\Enums\PaReferenceBlock;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;
use Modules\PublicAdministration\Rules\ValidPaCode;

/**
 * Rules and normalisation of the public administration fields of a sales document: CIG / CUP of the header and of the lines, the exemption reasons, the
 * reference block of the FatturaPA tree and the link to an NSO order.
 */
trait ValidatesPublicAdministrationFields
{
    /**
     * Upper cases and trims the codes, so "z1a2b3c4d5" and " Z1A2B3C4D5 " are the same CIG.
     */
    protected function normalizePublicAdministrationInput(): void
    {
        $merge = [];

        foreach (['pa_cig', 'pa_cup'] as $key) {
            if (is_string($this->input($key))) {
                $merge[$key] = PaCodeValidator::normalize($this->input($key)) ?: null;
            }
        }

        $items = $this->input('items');

        if (is_array($items)) {
            foreach ($items as $index => $item) {
                if (! is_array($item)) {
                    continue;
                }

                foreach (['pa_cig', 'pa_cup'] as $key) {
                    if (isset($item[$key]) && is_string($item[$key])) {
                        $items[$index][$key] = PaCodeValidator::normalize($item[$key]) ?: null;
                    }
                }
            }

            $merge['items'] = $items;
        }

        $this->merge($merge);
    }

    /**
     * @return array<string, mixed>
     */
    protected function publicAdministrationRules(?string $tenantId): array
    {
        $own = static fn (string $table) => Rule::exists($table, 'id')->where(static fn ($query) => $query->where('tenant_id', $tenantId));

        return [
            'pa_cig' => ['nullable', 'string', new ValidPaCode('cig')],
            'pa_cup' => ['nullable', 'string', new ValidPaCode('cup')],
            'pa_cig_exemption_reason' => ['nullable', Rule::enum(CigExemptionReason::class)],
            'pa_split_payment_exemption' => ['nullable', 'string', 'max:40'],
            'pa_reference_block' => ['nullable', Rule::enum(PaReferenceBlock::class)],
            'pa_reference_id' => ['nullable', 'string', 'max:20'],
            'pa_reference_date' => ['nullable', 'date'],
            'nso_order_id' => ['nullable', 'uuid', $own('nso_orders')],
            'items.*.pa_cig' => ['nullable', 'string', new ValidPaCode('cig')],
            'items.*.pa_cup' => ['nullable', 'string', new ValidPaCode('cup')],
            'items.*.nso_order_line_id' => ['nullable', 'uuid', $own('nso_order_lines')],
        ];
    }
}
