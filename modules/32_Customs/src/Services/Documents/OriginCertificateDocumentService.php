<?php

declare(strict_types=1);

namespace Modules\Customs\Services\Documents;

use App\Contracts\PdfGenerator;
use App\Models\Tenant;
use Modules\Customs\Enums\OriginCertificateType;
use Modules\Customs\Exceptions\CustomsException;
use Modules\Customs\Models\CustomsOriginCertificate;

/**
 * Prints a preferential origin certificate (EUR.1, EUR-MED or A.TR) as a bilingual PDF laid out in the numbered boxes of the movement
 * certificate. It is the company's print of the data for the customs endorsement: the certificate only has effect once the issuing
 * authority has endorsed it. A cancelled or replaced certificate is printed with a clear mark.
 */
final class OriginCertificateDocumentService
{
    /**
     * @var array<string, array{it: string, en: string, de: string, fr: string}>
     */
    private const array LABELS = [
        'title_eur1' => ['it' => 'Certificato di circolazione EUR.1', 'en' => 'Movement certificate EUR.1', 'de' => 'Warenverkehrsbescheinigung EUR.1', 'fr' => 'Certificat de circulation EUR.1'],
        'title_eur_med' => ['it' => 'Certificato di circolazione EUR-MED', 'en' => 'Movement certificate EUR-MED', 'de' => 'Warenverkehrsbescheinigung EUR-MED', 'fr' => 'Certificat de circulation EUR-MED'],
        'title_atr' => ['it' => 'Certificato di circolazione A.TR', 'en' => 'Movement certificate A.TR', 'de' => 'Warenverkehrsbescheinigung A.TR', 'fr' => 'Certificat de circulation A.TR'],
        'number' => ['it' => 'N. certificato', 'en' => 'Certificate No', 'de' => 'Bescheinigung Nr.', 'fr' => 'Certificat n°'],
        'exporter' => ['it' => '1. Esportatore', 'en' => '1. Exporter', 'de' => '1. Ausführer', 'fr' => '1. Exportateur'],
        'consignee' => ['it' => '3. Destinatario', 'en' => '3. Consignee', 'de' => '3. Empfänger', 'fr' => '3. Destinataire'],
        'origin_country' => ['it' => '4. Paese di origine', 'en' => '4. Country of origin', 'de' => '4. Ursprungsland', 'fr' => '4. Pays d\'origine'],
        'destination_country' => ['it' => '5. Paese di destinazione', 'en' => '5. Country of destination', 'de' => '5. Bestimmungsland', 'fr' => '5. Pays de destination'],
        'transport' => ['it' => '6. Trasporto', 'en' => '6. Transport details', 'de' => '6. Beförderungsangaben', 'fr' => '6. Transport'],
        'remarks' => ['it' => '7. Osservazioni', 'en' => '7. Remarks', 'de' => '7. Bemerkungen', 'fr' => '7. Observations'],
        'goods' => ['it' => '8. Merci', 'en' => '8. Goods', 'de' => '8. Waren', 'fr' => '8. Marchandises'],
        'hs_code' => ['it' => 'Voce SA', 'en' => 'HS code', 'de' => 'HS-Code', 'fr' => 'Code SH'],
        'criterion' => ['it' => 'Criterio di origine', 'en' => 'Origin criterion', 'de' => 'Ursprungskriterium', 'fr' => 'Critère d\'origine'],
        'quantity' => ['it' => 'Quantità', 'en' => 'Quantity', 'de' => 'Menge', 'fr' => 'Quantité'],
        'gross' => ['it' => '9. Peso lordo kg', 'en' => '9. Gross mass kg', 'de' => '9. Rohmasse kg', 'fr' => '9. Masse brute kg'],
        'value' => ['it' => 'Valore', 'en' => 'Value', 'de' => 'Wert', 'fr' => 'Valeur'],
        'invoice' => ['it' => '10. Fattura', 'en' => '10. Invoice', 'de' => '10. Rechnung', 'fr' => '10. Facture'],
        'authority' => ['it' => '11. Autorità di rilascio (visto doganale)', 'en' => '11. Issuing authority (customs endorsement)', 'de' => '11. Ausstellende Behörde (Zollvermerk)', 'fr' => '11. Autorité de délivrance (visa de la douane)'],
        'place_date' => ['it' => 'Luogo e data', 'en' => 'Place and date', 'de' => 'Ort und Datum', 'fr' => 'Lieu et date'],
        'valid_until' => ['it' => 'Valido fino al', 'en' => 'Valid until', 'de' => 'Gültig bis', 'fr' => 'Valable jusqu\'au'],
        'declaration' => ['it' => '12. Dichiarazione dell\'esportatore', 'en' => '12. Declaration by the exporter', 'de' => '12. Erklärung des Ausführers', 'fr' => '12. Déclaration de l\'exportateur'],
        'declaration_text' => [
            'it' => 'Il sottoscritto dichiara che le merci sopra descritte soddisfano le condizioni richieste per il rilascio del presente certificato.',
            'en' => 'The undersigned declares that the goods described above meet the conditions required for the issue of this certificate.',
            'de' => 'Der Unterzeichnete erklärt, dass die oben bezeichneten Waren die für die Ausstellung dieser Bescheinigung erforderlichen Voraussetzungen erfüllen.',
            'fr' => 'Le soussigné déclare que les marchandises désignées ci-dessus remplissent les conditions requises pour l\'obtention du présent certificat.',
        ],
        'agreement' => ['it' => 'Accordo', 'en' => 'Agreement', 'de' => 'Abkommen', 'fr' => 'Accord'],
        'status_cancelled' => ['it' => 'ANNULLATO', 'en' => 'CANCELLED', 'de' => 'ANNULLIERT', 'fr' => 'ANNULÉ'],
        'status_replaced' => ['it' => 'SOSTITUITO', 'en' => 'REPLACED', 'de' => 'ERSETZT', 'fr' => 'REMPLACÉ'],
        'replaces' => ['it' => 'Sostituisce il certificato', 'en' => 'Replaces certificate', 'de' => 'Ersetzt Bescheinigung', 'fr' => 'Remplace le certificat'],
        'identifier' => ['it' => 'EORI / UID / esportatore autorizzato', 'en' => 'EORI / UID / authorised exporter', 'de' => 'EORI / UID / ermächtigter Ausführer', 'fr' => 'EORI / IDE / exportateur autorisé'],
    ];

    public function __construct(private readonly PdfGenerator $pdf) {}

    /**
     * @param  string  $pair  one of the keys of {@see CustomsDocumentService::LanguagePairs}
     *
     * @throws CustomsException when the language pair is unknown
     */
    public function render(CustomsOriginCertificate $certificate, Tenant $tenant, string $pair = 'it_en'): string
    {
        $languages = CustomsDocumentService::LanguagePairs[$pair] ?? throw new CustomsException('The language pair must be it_en, it_de or it_fr.');
        $certificate->load('lines');
        $type = OriginCertificateType::from($certificate->certificate_type);
        $labels = [];

        foreach (self::LABELS as $key => $translations) {
            $labels[$key] = [$translations[$languages[0]], $translations[$languages[1]]];
        }

        return $this->pdf->render('customs::origin-certificate', [
            'certificate' => $certificate,
            'tenant' => $tenant,
            'languages' => $languages,
            'labels' => $labels,
            'titleKey' => 'title_'.$type->value,
            'statusKey' => $certificate->status === 'issued' ? null : 'status_'.$certificate->status,
            'replacesNumber' => $certificate->replaces_id === null
                ? null
                : CustomsOriginCertificate::query()->whereKey($certificate->replaces_id)->value('certificate_number'),
            'totalGross' => number_format((float) $certificate->lines->sum('gross_weight_kg'), 3, '.', ''),
            'totalValue' => number_format((float) $certificate->lines->sum('value'), 2, '.', ''),
        ]);
    }
}
