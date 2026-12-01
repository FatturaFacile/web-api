<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Services;

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Exceptions\MissingTariffException;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceResult;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionLine;
use Modules\PackagingCompliance\Domain\ValueObjects\LegalNotice;

/**
 * Italy: the CONAI environmental contribution (Contributo Ambientale CONAI, CAC) on the packaging of the goods sold and the returnable packaging deposits
 * (cauzioni per imballaggi a rendere) of art. 15 c. 1 n. 4 DPR 633/72, excluded from the VAT base (SDI nature N1) until the container is not returned.
 *
 * The weight of every packaging level (primary, secondary, tertiary) is summed by material and priced at the tariff valid on the document date. The status of
 * the customer decides what happens to the contribution: it is itemized (standard user), settled and only mentioned by the legend "Contributo Ambientale
 * CONAI assolto" (producer / first assignee, small trader), reduced by the plafond of the habitual exporter (Mod. 6.5) or not charged (exempt customer,
 * goods leaving Italy). VAT follows the rate of the goods the packaging belongs to.
 */
final class ItConaiContributoAmbientaleArt15CauzioniStrategy extends AbstractComplianceStrategy
{
    public function __construct(private readonly PackagingWeightCalculator $calculator, string $standardVatRate = '22')
    {
        parent::__construct($standardVatRate);
    }

    public function country(): string
    {
        return 'IT';
    }

    public function depositRegime(): DepositRegime
    {
        return DepositRegime::ItArt15N1;
    }

    public function depositNoticeCode(): string
    {
        return 'DEPOSIT_IT_ART15_N1';
    }

    /**
     * @return list<DeclarationForm>
     */
    public function declarationForms(): array
    {
        return DeclarationForm::forCountry('IT');
    }

    public function compute(ComplianceContext $context): ComplianceResult
    {
        [$groups, $upstream] = $this->weightsByMaterial($context);

        $contributions = [];

        foreach ($groups as $group) {
            $tariff = $context->tariffs->find(TariffScheme::Conai, $group['material']);

            if ($tariff === null) {
                throw new MissingTariffException(TariffScheme::Conai->value, $group['material'], $context->date);
            }

            $contributions[] = $this->line(
                $context,
                $tariff,
                $group['material'],
                $group['tax_rate'],
                $group['weight'],
                '0',
                Dec::mul($group['weight'], $tariff->weightRate()),
            );
        }

        $display = $this->displayMode($context, $this->defaultDisplay($context->customer->status));

        return new ComplianceResult('IT', $display, $contributions, $this->notices($context, $display, $contributions, $upstream));
    }

    /**
     * @return array{0: list<array{material: string, tax_rate: string, weight: string}>, 1: bool}
     */
    private function weightsByMaterial(ComplianceContext $context): array
    {
        $groups = [];
        $upstream = false;

        foreach ($context->lines as $line) {
            foreach ($this->calculator->breakdown($line->profile, $line->quantity) as $level) {
                if ($level->material === PackagingMaterial::None || ! Dec::isPositive($level->weightKg)) {
                    continue;
                }

                if ($level->spec->conaiPaidUpstream) {
                    $upstream = true;

                    continue;
                }

                $key = $level->material->value.'|'.$line->taxRate;
                $groups[$key] ??= ['material' => $level->material->value, 'tax_rate' => $line->taxRate, 'weight' => '0'];
                $groups[$key]['weight'] = Dec::add($groups[$key]['weight'], $level->weightKg);
            }
        }

        ksort($groups);

        return [array_values($groups), $upstream];
    }

    private function defaultDisplay(ConaiStatus $status): DisplayMode
    {
        return match ($status) {
            ConaiStatus::StandardUtilizzatore, ConaiStatus::EsportatoreAbitualeMod65 => DisplayMode::Itemized,
            ConaiStatus::ProduttorePrimoCessionario, ConaiStatus::PiccoloCommerciante, ConaiStatus::Exempt => DisplayMode::Legend,
        };
    }

    /**
     * @param  list<ContributionLine>  $contributions
     * @return list<LegalNotice>
     */
    private function notices(ComplianceContext $context, DisplayMode $display, array $contributions, bool $upstream): array
    {
        $notices = [];

        if ($this->isExport($context)) {
            return $contributions === [] ? [] : [new LegalNotice('CONAI_EXPORT_EXEMPT')];
        }

        if ($context->customer->status === ConaiStatus::Exempt) {
            return $contributions === [] ? [] : [new LegalNotice('CONAI_EXEMPT')];
        }

        $plafond = $context->customer->plafondOn($context->date);

        if ($context->customer->status === ConaiStatus::EsportatoreAbitualeMod65 && Dec::isPositive($plafond) && $contributions !== []) {
            $notices[] = new LegalNotice('CONAI_MOD_6_5_EXEMPTION', [
                'percentage' => Dec::round($plafond, 2),
                'protocol' => (string) $context->customer->protocolReference,
            ]);
        }

        if (($display === DisplayMode::Legend && $contributions !== []) || $upstream) {
            $notices[] = new LegalNotice('CONAI_PAID');
        }

        return $notices;
    }
}
