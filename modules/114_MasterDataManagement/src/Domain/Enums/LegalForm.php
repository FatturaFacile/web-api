<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum LegalForm: string
{
    case SA_AG = 'SA_AG';
    case Sagl_GmbH = 'Sagl_GmbH';
    case SRL = 'SRL';
    case SPA = 'SPA';
    case DittaIndividuale = 'DittaIndividuale';
    case Other = 'Other';

    /**
     * Maps the legal form text of a registry (or the suffix of a company name) to the normalised form.
     */
    public static function fromText(?string $text): self
    {
        $flat = mb_strtolower(trim(str_replace(["'", '’'], '', (string) $text)));
        $flat = trim((string) preg_replace('/[.\s\-]+/u', ' ', $flat));

        return match (true) {
            $flat === '' => self::Other,
            (bool) preg_match('/\b(s ?r ?l ?s?|societ[aà] a responsabilit[aà] limitata( semplificata)?)\b/u', $flat) => self::SRL,
            (bool) preg_match('/\b(s ?p ?a|societ[aà] per azioni)\b/u', $flat) => self::SPA,
            (bool) preg_match('/\b(sagl|gmbh|s ?[aà] ?r ?l|societ[aà] a garanzia limitata|gesellschaft mit beschr[aä]nkter haftung|soci[eé]t[eé] [aà] responsabilit[eé] limit[eé]e)\b/u', $flat) => self::Sagl_GmbH,
            (bool) preg_match('/\b(s ?a|ag|aktiengesellschaft|soci[eé]t[eé] anonyme|societ[aà] anonima)\b/u', $flat) => self::SA_AG,
            (bool) preg_match('/\b(ditta individuale|impresa individuale|einzelunternehmen|entreprise individuelle)\b/u', $flat) => self::DittaIndividuale,
            default => self::Other,
        };
    }
}
