<?php

declare(strict_types=1);

namespace Modules\Esterometro\Domain\Enums;

/**
 * FatturaPA self-invoice & integration document types of the Esterometro workflow.
 *
 * Buyer-issued types (TD16-TD20, TD28) swap the parties: the supplier is the cedente, the company the cessionario.
 * Same-party types (TD21 splafonamento, TD27 self-consumption) are issued by the company to itself: cedente and
 * cessionario are both the company. TD22/TD23 (bonded warehouse extraction) live in 89_BondedWarehouses and TD26 is an
 * ordinary sale to a customer handled by the sales invoicing flow, so neither is part of this workflow.
 */
enum SelfInvoiceDocumentType: string
{
    case TD16 = 'TD16';
    case TD17 = 'TD17';
    case TD18 = 'TD18';
    case TD19 = 'TD19';
    case TD20 = 'TD20';
    case TD21 = 'TD21';
    case TD27 = 'TD27';
    case TD28 = 'TD28';

    public function description(): string
    {
        return match ($this) {
            self::TD16 => 'Integrazione fattura reverse charge interno',
            self::TD17 => "Integrazione/autofattura per acquisto servizi dall'estero",
            self::TD18 => 'Integrazione per acquisto di beni intracomunitari',
            self::TD19 => 'Integrazione/autofattura per acquisto di beni ex art.17 c.2 DPR 633/72',
            self::TD20 => 'Autofattura per regolarizzazione e integrazione delle fatture (art.6 c.8 d.lgs. 471/97)',
            self::TD21 => 'Autofattura per splafonamento',
            self::TD27 => 'Fattura per autoconsumo o per cessioni gratuite senza rivalsa',
            self::TD28 => 'Acquisti da San Marino con IVA / senza addebito d\'imposta',
        };
    }

    public function legalReference(): string
    {
        return match ($this) {
            self::TD16 => 'Art. 17 c.5-6 DPR 633/72 (Reverse charge interno)',
            self::TD17 => 'Art. 17 c.2 / Art. 7-ter DPR 633/72 (Servizi da soggetto estero)',
            self::TD18 => 'Art. 38 DL 331/93 (Acquisto intracomunitario di beni)',
            self::TD19 => 'Art. 17 c.2 DPR 633/72 (Beni già in Italia da soggetto estero)',
            self::TD20 => 'Art. 6 c.8 e 9-bis D.Lgs. 471/97 (Regolarizzazione autofattura)',
            self::TD21 => 'Art. 1 c.1 lett. c) DL 746/83 (Splafonamento del plafond esportatore abituale)',
            self::TD27 => 'Art. 2 c.2 n.5 e art. 3 c.3 DPR 633/72 (Autoconsumo e cessioni gratuite)',
            self::TD28 => 'DM 21/06/2021 (Acquisti da San Marino)',
        };
    }

    public function defaultTransactionNature(): TransactionNature
    {
        return match ($this) {
            self::TD16 => TransactionNature::DomesticRc,
            self::TD17 => TransactionNature::Services,
            self::TD18 => TransactionNature::Goods,
            self::TD19 => TransactionNature::GoodsInItaly,
            self::TD20 => TransactionNature::Regularization,
            self::TD21 => TransactionNature::Splafonamento,
            self::TD27 => TransactionNature::SelfConsumption,
            self::TD28 => TransactionNature::SanMarino,
        };
    }

    public function soggettoEmittente(): string
    {
        return 'CC';
    }

    /**
     * Same-party documents are issued by the cedente itself: the SoggettoEmittente element is not written.
     */
    public function writesSoggettoEmittente(): bool
    {
        return ! $this->isSameParty();
    }

    public function requiresForeignSupplier(): bool
    {
        return in_array($this, [self::TD17, self::TD18, self::TD19], true);
    }

    public function isSanMarino(): bool
    {
        return $this === self::TD28;
    }

    public function isRegularization(): bool
    {
        return $this === self::TD20;
    }

    /**
     * The company is both cedente and cessionario (TD21, TD27): no supplier master data is needed.
     */
    public function isSameParty(): bool
    {
        return in_array($this, [self::TD21, self::TD27], true);
    }

    /**
     * Whether the document goes in the sales register (art. 23 DPR 633/72).
     *
     * TD20 does not: its VAT is paid with the F24 under art. 6 c.8 D.Lgs. 471/97 and only deducted afterwards in the
     * purchase register, so a sales entry would charge the tax twice. TD21 and TD27 charge the VAT of the company itself.
     */
    public function postsSalesRegisterEntry(): bool
    {
        return $this !== self::TD20;
    }

    /**
     * Whether the document goes in the purchase register (art. 25 DPR 633/72). Same-party documents never do: the VAT
     * of a splafonamento or of a self-consumption is not deductible.
     */
    public function postsPurchaseRegisterEntry(): bool
    {
        return ! $this->isSameParty();
    }

    /**
     * Whether the VAT of the document is charged to the company without a right of deduction.
     */
    public function hasNonDeductibleVat(): bool
    {
        return $this->isSameParty();
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_column(self::cases(), 'value');
    }
}
