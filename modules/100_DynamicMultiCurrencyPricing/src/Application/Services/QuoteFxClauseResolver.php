<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\Translation;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Str;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;

/**
 * The contractual FX price-revision clause of a quote PDF. When the price list of the quote asks for it (`fx_clause_enabled`) and prices in the
 * currency of the quote, the clause text of the price list template, in the language the PDF is rendered in, is filled with the reference rate
 * (1 EUR = 0.9500 CHF), the FX source (BNS / BCE), the tolerance threshold and the validity date. The texts are the `PDF.QUOTE.FX_CLAUSE.*`
 * translations of the API (IT, DE, FR, EN; a company can override them), read from the translation table.
 */
final class QuoteFxClauseResolver
{
    public const string STANDARD_TEMPLATE = 'PDF.QUOTE.FX_CLAUSE.STANDARD';

    public const string TITLE_KEY = 'PDF.QUOTE.FX_CLAUSE.TITLE';

    public function __construct(
        private readonly PriceListLocator $priceLists,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * The clause a quote or order PDF prints, in the active language; null when the document carries no clause.
     *
     * @return array{title: string, body: string, rate_line: string, source: string, threshold: string, price_list_code: string}|null
     */
    public function forDocument(Model $document): ?array
    {
        $tenant = $document->relationLoaded('tenant') ? $document->getRelation('tenant') : null;

        return $tenant === null
            ? $this->resolve($document)
            : $this->tenants->runWithTenant($tenant, fn (): ?array => $this->resolve($document));
    }

    /**
     * The clause of a price list in a language, as the quote PDF prints it (the settings screen shows it before the list is used).
     *
     * @return array{title: string, body: string, rate_line: string, source: string, threshold: string, price_list_code: string}|null
     */
    public function previewFor(CurrencyPriceList $list, string $locale): ?array
    {
        return $this->build($list, $locale, null);
    }

    /**
     * @return array{title: string, body: string, rate_line: string, source: string, threshold: string, price_list_code: string}|null
     */
    private function resolve(Model $document): ?array
    {
        $currency = strtoupper((string) $document->getAttribute('currency'));
        $priceListId = $document->getAttribute('price_list_id');
        $date = $document->getAttribute('date');
        $list = $this->priceLists->forDocument($priceListId === null ? null : (string) $priceListId, $currency, $date instanceof CarbonInterface ? $date : null);

        if ($list === null || ! $list->fx_clause_enabled || $list->target_currency->value !== $currency) {
            return null;
        }

        $validUntil = $document->getAttribute('valid_until');

        return $this->build($list, app()->getLocale(), $validUntil instanceof CarbonInterface ? $validUntil : null);
    }

    /**
     * @return array{title: string, body: string, rate_line: string, source: string, threshold: string, price_list_code: string}|null
     */
    private function build(CurrencyPriceList $list, string $locale, ?CarbonInterface $validUntil): ?array
    {
        $rule = $list->corridorRule;
        $reference = Decimal::of((string) ($rule === null ? $list->pegged_fx_rate : $rule->reference_fx_rate), 4);
        $threshold = $this->percent((string) ($list->fx_clause_threshold_pct ?? config('fx_pricing.default_corridor_tolerance_pct', '2.5')));
        $source = $this->text('PDF.QUOTE.FX_CLAUSE.SOURCE_'.$list->fx_source->value, [], $locale) ?? $list->fx_source->value;
        $replace = [
            'base' => $list->base_currency->value,
            'target' => $list->target_currency->value,
            'rate' => $reference,
            'rate_line' => '1 '.$list->base_currency->value.' = '.$reference.' '.$list->target_currency->value,
            'source' => $source,
            'threshold' => $threshold,
            'valid_until' => $validUntil?->toDateString() ?? '',
        ];

        $body = $this->text((string) $list->fx_clause_template_key, $replace, $locale) ?? $this->text(self::STANDARD_TEMPLATE, $replace, $locale);
        $title = $this->text(self::TITLE_KEY, $replace, $locale);

        if ($body === null || $title === null) {
            Log::warning('FX clause template missing for the PDF language.', ['price_list_id' => (string) $list->id, 'locale' => $locale]);

            return null;
        }

        return [
            'title' => $title,
            'body' => $body,
            'rate_line' => $replace['rate_line'],
            'source' => $source,
            'threshold' => $threshold,
            'price_list_code' => (string) $list->code,
        ];
    }

    /**
     * One translation in the language (or its base language, for a regional variant), with the `:placeholders` filled; the company's own text
     * wins over the shipped one.
     *
     * @param  array<string, string>  $replace
     */
    private function text(string $key, array $replace, string $locale): ?string
    {
        if ($key === '' || ! str_starts_with($key, 'PDF.QUOTE.FX_CLAUSE.')) {
            return null;
        }

        foreach (array_unique([$locale, Str::before($locale, '-')]) as $candidate) {
            $value = Translation::query()
                ->where('locale', $candidate)
                ->where('key', $key)
                ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
                ->value('value');

            if ($value !== null && $value !== '') {
                $pairs = [];

                foreach ($replace as $name => $replacement) {
                    $pairs[':'.$name] = $replacement;
                }

                // strtr tries the longest placeholder first, so `:rate_line` is never cut at `:rate`.
                return strtr((string) $value, $pairs);
            }
        }

        return null;
    }

    private function percent(string $value): string
    {
        $text = Decimal::of($value, 4);

        return str_contains($text, '.') ? rtrim(rtrim($text, '0'), '.') : $text;
    }
}
