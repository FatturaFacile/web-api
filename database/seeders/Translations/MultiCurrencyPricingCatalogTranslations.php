<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalog texts of the dynamic multi-currency price lists (Issue #455) owned by the API: the enumeration labels (`FXP.V.<ENUM>.<value>`), the error
 * codes the client translates (`FXP.ERR.<code>`), the names of the shipped rounding profiles (`FXP.ROUNDING.<CODE>`) and the contractual FX
 * adjustment clause of the quote PDF in the four languages (`PDF.QUOTE.FX_CLAUSE.*`, with the placeholders :rate_line, :rate, :base, :target,
 * :source, :threshold and :valid_until). The screens of the Angular client are in MultiCurrencyPricingUiFrontendTranslations.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal and regulatory
 * acronyms (BNS / SNB, BCE / ECB, ESTV / AFC, CHF, EUR, USD, GBP) stay untranslated.
 */
final class MultiCurrencyPricingCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::values(),
            self::errors(),
            self::roundingProfiles(),
            self::clause(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * Keys of the shipped rounding profiles (code => name key), used by the profile seeder.
     *
     * @return array<string, string>
     */
    public static function profileNameKeys(): array
    {
        $keys = [];

        foreach (array_keys(self::roundingProfiles()) as $key) {
            $keys[substr($key, strlen('FXP.ROUNDING.'))] = $key;
        }

        return $keys;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'FXP.V.CURRENCY.CHF' => ['Franco svizzero (CHF)', 'Swiss franc (CHF)', 'Schweizer Franken (CHF)', 'Franc suisse (CHF)'],
            'FXP.V.CURRENCY.EUR' => ['Euro (EUR)', 'Euro (EUR)', 'Euro (EUR)', 'Euro (EUR)'],
            'FXP.V.CURRENCY.USD' => ['Dollaro USA (USD)', 'US dollar (USD)', 'US-Dollar (USD)', 'Dollar américain (USD)'],
            'FXP.V.CURRENCY.GBP' => ['Sterlina (GBP)', 'Pound sterling (GBP)', 'Pfund Sterling (GBP)', 'Livre sterling (GBP)'],
            'FXP.V.CURRENCY.ANY' => ['Tutte le valute', 'Any currency', 'Alle Währungen', 'Toutes les devises'],

            'FXP.V.PEG_SOURCE.BASE_PRICE_LIST' => ['Listino base', 'Base price list', 'Basispreisliste', 'Liste de prix de base'],
            'FXP.V.PEG_SOURCE.LAST_PURCHASE_COST' => ['Ultimo costo d’acquisto', 'Last purchase cost', 'Letzter Einkaufspreis', 'Dernier coût d’achat'],
            'FXP.V.PEG_SOURCE.STANDARD_COST' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],

            'FXP.V.FX_SOURCE.SNB_BNS' => ['BNS (Banca nazionale svizzera)', 'SNB (Swiss National Bank)', 'SNB (Schweizerische Nationalbank)', 'BNS (Banque nationale suisse)'],
            'FXP.V.FX_SOURCE.ECB_BCE' => ['BCE (Banca centrale europea)', 'ECB (European Central Bank)', 'EZB (Europäische Zentralbank)', 'BCE (Banque centrale européenne)'],
            'FXP.V.FX_SOURCE.ESTV_AFC' => ['AFC / ESTV (media mensile)', 'ESTV / AFC (monthly average)', 'ESTV (Monatsmittelkurs)', 'AFC / ESTV (moyenne mensuelle)'],
            'FXP.V.FX_SOURCE.MANUAL' => ['Tasso manuale', 'Manual rate', 'Manueller Kurs', 'Taux manuel'],

            'FXP.V.ROUNDING_STRATEGY.SWISS_5_RAPPEN' => ['5 Rappen svizzeri (0,05)', 'Swiss 5 Rappen (0.05)', '5 Rappen (0.05)', '5 centimes suisses (0,05)'],
            'FXP.V.ROUNDING_STRATEGY.PSYCHOLOGICAL_90' => ['Psicologico .90', 'Psychological .90', 'Psychologisch .90', 'Psychologique .90'],
            'FXP.V.ROUNDING_STRATEGY.PSYCHOLOGICAL_95' => ['Psicologico .95', 'Psychological .95', 'Psychologisch .95', 'Psychologique .95'],
            'FXP.V.ROUNDING_STRATEGY.PSYCHOLOGICAL_99' => ['Psicologico .99', 'Psychological .99', 'Psychologisch .99', 'Psychologique .99'],
            'FXP.V.ROUNDING_STRATEGY.HALF_UP_2_DECIMALS' => ['Centesimo (2 decimali)', 'Cent (2 decimals)', 'Rappen (2 Dezimalstellen)', 'Centime (2 décimales)'],
            'FXP.V.ROUNDING_STRATEGY.INDUSTRIAL_4_DECIMALS' => ['Industriale (4 decimali)', 'Industrial (4 decimals)', 'Industriell (4 Dezimalstellen)', 'Industriel (4 décimales)'],
            'FXP.V.ROUNDING_STRATEGY.CUSTOM_STEP' => ['Passo personalizzato', 'Custom step', 'Eigene Schrittweite', 'Pas personnalisé'],

            'FXP.V.ROUNDING_DIRECTION.NEAREST' => ['Al più vicino', 'To the nearest', 'Zum nächsten Wert', 'Au plus proche'],
            'FXP.V.ROUNDING_DIRECTION.UP' => ['Sempre per eccesso', 'Always up', 'Immer aufrunden', 'Toujours par excès'],
            'FXP.V.ROUNDING_DIRECTION.DOWN' => ['Sempre per difetto', 'Always down', 'Immer abrunden', 'Toujours par défaut'],

            'FXP.V.CORRIDOR_STATUS.IN_CORRIDOR' => ['Nel corridoio', 'In corridor', 'Im Korridor', 'Dans le corridor'],
            'FXP.V.CORRIDOR_STATUS.WARNING' => ['Fuori corridoio', 'Outside corridor', 'Ausserhalb des Korridors', 'Hors du corridor'],
            'FXP.V.CORRIDOR_STATUS.BREACH_PROPOSAL_READY' => ['Riprezzamento proposto', 'Repricing proposed', 'Neupreisung vorgeschlagen', 'Retarification proposée'],

            'FXP.V.BREACH_DIRECTION.ABOVE_UPPER' => ['Sopra il limite superiore', 'Above the upper bound', 'Über der Obergrenze', 'Au-dessus de la limite haute'],
            'FXP.V.BREACH_DIRECTION.BELOW_LOWER' => ['Sotto il limite inferiore', 'Below the lower bound', 'Unter der Untergrenze', 'Sous la limite basse'],

            'FXP.V.PROPOSAL_STATUS.PENDING' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'FXP.V.PROPOSAL_STATUS.APPLIED' => ['Applicata', 'Applied', 'Angewendet', 'Appliquée'],
            'FXP.V.PROPOSAL_STATUS.DISMISSED' => ['Scartata', 'Dismissed', 'Verworfen', 'Écartée'],

            'FXP.V.DOC_TYPE.QUOTE' => ['Preventivo', 'Quote', 'Offerte', 'Devis'],
            'FXP.V.DOC_TYPE.SALES_ORDER' => ['Ordine di vendita', 'Sales order', 'Verkaufsauftrag', 'Commande de vente'],

            'FXP.V.ALERT_STATUS.BLOCKED' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            'FXP.V.ALERT_STATUS.APPROVED_OVERRIDE' => ['Sbloccato dal responsabile', 'Unlocked by a manager', 'Von der Leitung freigegeben', 'Débloqué par un responsable'],
            'FXP.V.ALERT_STATUS.REJECTED' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],

            'FXP.V.MARGIN_STATUS.OK' => ['Margine conforme', 'Margin on target', 'Marge im Soll', 'Marge conforme'],
            'FXP.V.MARGIN_STATUS.BREACHED' => ['Margine sotto il minimo', 'Margin below minimum', 'Marge unter dem Minimum', 'Marge sous le minimum'],
            'FXP.V.MARGIN_STATUS.UNAVAILABLE' => ['Margine non calcolabile', 'Margin not available', 'Marge nicht berechenbar', 'Marge non calculable'],

            'FXP.V.REPRICE_ACTION.UPDATE' => ['Aggiornato', 'Updated', 'Aktualisiert', 'Mis à jour'],
            'FXP.V.REPRICE_ACTION.KEEP_OVERRIDE' => ['Override manuale mantenuto', 'Manual override kept', 'Manuelle Anpassung beibehalten', 'Dérogation manuelle conservée'],
            'FXP.V.REPRICE_ACTION.RECALCULATE_OVERRIDE' => ['Override manuale ricalcolato', 'Manual override recalculated', 'Manuelle Anpassung neu berechnet', 'Dérogation manuelle recalculée'],
            'FXP.V.REPRICE_ACTION.NO_BASE' => ['Nessuna base di prezzo', 'No price base', 'Keine Preisbasis', 'Aucune base de prix'],

            'FXP.V.THRESHOLD_SOURCE.LINE_OVERRIDE' => ['Override della riga', 'Line override', 'Zeilenvorgabe', 'Dérogation de ligne'],
            'FXP.V.THRESHOLD_SOURCE.PRODUCT_POLICY' => ['Politica del prodotto', 'Product policy', 'Produktrichtlinie', 'Politique du produit'],
            'FXP.V.THRESHOLD_SOURCE.CATEGORY_POLICY' => ['Politica della categoria', 'Category policy', 'Kategorierichtlinie', 'Politique de la catégorie'],
            'FXP.V.THRESHOLD_SOURCE.PRICE_LIST' => ['Listino', 'Price list', 'Preisliste', 'Liste de prix'],
            'FXP.V.THRESHOLD_SOURCE.TENANT_DEFAULT' => ['Default aziendale', 'Company default', 'Firmenstandard', 'Valeur par défaut de l’entreprise'],
            'FXP.V.THRESHOLD_SOURCE.SYSTEM_DEFAULT' => ['Default di sistema', 'System default', 'Systemstandard', 'Valeur par défaut du système'],

            'FXP.V.COST_BASIS.LAST_PURCHASE_COST' => ['Ultimo costo d’acquisto', 'Last purchase cost', 'Letzter Einkaufspreis', 'Dernier coût d’achat'],
            'FXP.V.COST_BASIS.STANDARD_COST' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],
            'FXP.V.NO_MARGIN_REASON.no_product' => ['Riga senza prodotto', 'Line without a product', 'Zeile ohne Produkt', 'Ligne sans produit'],
            'FXP.V.NO_MARGIN_REASON.no_cost' => ['Nessun costo d’acquisto noto', 'No purchase cost known', 'Kein Einkaufspreis bekannt', 'Aucun coût d’achat connu'],
            'FXP.V.NO_MARGIN_REASON.no_rate' => ['Nessun tasso di cambio recente', 'No recent exchange rate', 'Kein aktueller Wechselkurs', 'Aucun taux de change récent'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'FXP.ERR.rounding_tier_invalid' => ['Una fascia di arrotondamento usa una strategia non valida.', 'A rounding tier uses an invalid strategy.', 'Eine Rundungsstufe verwendet eine ungültige Strategie.', 'Un palier d’arrondi utilise une stratégie non valide.'],
            'FXP.ERR.rounding_tier_range' => ['Una fascia di arrotondamento ha il limite superiore non maggiore dell’inferiore.', 'A rounding tier has an upper bound that is not above its lower bound.', 'Bei einer Rundungsstufe liegt die Obergrenze nicht über der Untergrenze.', 'Un palier d’arrondi a une limite haute qui n’est pas supérieure à la limite basse.'],
            'FXP.ERR.rounding_tier_overlap' => ['Le fasce di arrotondamento si sovrappongono.', 'The rounding tiers overlap.', 'Die Rundungsstufen überschneiden sich.', 'Les paliers d’arrondi se chevauchent.'],
            'FXP.ERR.rounding_step_required' => ['Il passo di arrotondamento è obbligatorio e deve essere maggiore di zero.', 'The rounding step is required and must be greater than zero.', 'Die Rundungsschrittweite ist erforderlich und muss grösser als null sein.', 'Le pas d’arrondi est obligatoire et doit être supérieur à zéro.'],
            'FXP.ERR.rounding_profile_in_use' => ['Il profilo è usato da almeno un listino e non può essere eliminato.', 'The profile is used by at least one price list and cannot be deleted.', 'Das Profil wird von mindestens einer Preisliste verwendet und kann nicht gelöscht werden.', 'Le profil est utilisé par au moins une liste de prix et ne peut pas être supprimé.'],
            'FXP.ERR.rounding_profile_read_only' => ['I profili forniti dal sistema sono di sola lettura: duplicalo per modificarlo.', 'The shipped profiles are read-only: duplicate it to change it.', 'Die mitgelieferten Profile sind schreibgeschützt: Duplizieren Sie es, um es zu ändern.', 'Les profils fournis sont en lecture seule : dupliquez-le pour le modifier.'],
            'FXP.ERR.same_currency' => ['La valuta di base e la valuta di destinazione devono essere diverse.', 'The base currency and the target currency must differ.', 'Basiswährung und Zielwährung müssen verschieden sein.', 'La devise de base et la devise cible doivent être différentes.'],
            'FXP.ERR.fx_rate_invalid' => ['Il tasso di cambio deve essere maggiore di zero.', 'The exchange rate must be greater than zero.', 'Der Wechselkurs muss grösser als null sein.', 'Le taux de change doit être supérieur à zéro.'],
            'FXP.ERR.base_price_list_required' => ['Con ancoraggio al listino base occorre scegliere il listino.', 'A base price list is required when the list is pegged to a base price list.', 'Bei Kopplung an eine Basispreisliste muss die Preisliste gewählt werden.', 'Une liste de prix de base est requise lorsque la liste est adossée à une liste de base.'],
            'FXP.ERR.validity_range_invalid' => ['La data di fine validità precede quella di inizio.', 'The validity end date is before the start date.', 'Das Gültigkeitsende liegt vor dem Beginn.', 'La date de fin de validité précède la date de début.'],
            'FXP.ERR.code_taken' => ['Esiste già un listino con questo codice.', 'A price list with this code already exists.', 'Eine Preisliste mit diesem Code existiert bereits.', 'Une liste de prix avec ce code existe déjà.'],
            'FXP.ERR.price_invalid' => ['Il prezzo deve essere maggiore di zero.', 'The price must be greater than zero.', 'Der Preis muss grösser als null sein.', 'Le prix doit être supérieur à zéro.'],
            'FXP.ERR.item_exists' => ['Il prodotto è già presente nel listino.', 'The product is already in the price list.', 'Das Produkt ist bereits in der Preisliste.', 'Le produit figure déjà dans la liste de prix.'],
            'FXP.ERR.no_base_amount' => ['Per il prodotto non esiste una base di prezzo (listino base, costo o tasso recente).', 'The product has no price base (base price list, cost or recent rate).', 'Für das Produkt gibt es keine Preisbasis (Basisliste, Kosten oder aktueller Kurs).', 'Le produit n’a pas de base de prix (liste de base, coût ou taux récent).'],
            'FXP.ERR.fx_rate_unavailable' => ['Nessun tasso di cambio recente disponibile per la coppia.', 'No recent exchange rate is available for the pair.', 'Für das Währungspaar ist kein aktueller Wechselkurs verfügbar.', 'Aucun taux de change récent n’est disponible pour la paire.'],
            'FXP.ERR.currency_unsupported' => ['La valuta non è supportata dai listini dinamici.', 'The currency is not supported by the dynamic price lists.', 'Die Währung wird von den dynamischen Preislisten nicht unterstützt.', 'La devise n’est pas prise en charge par les listes de prix dynamiques.'],
            'FXP.ERR.price_list_not_found' => ['Listino non trovato.', 'Price list not found.', 'Preisliste nicht gefunden.', 'Liste de prix introuvable.'],
            'FXP.ERR.proposal_not_pending' => ['La proposta è già stata gestita.', 'The proposal has already been handled.', 'Der Vorschlag wurde bereits bearbeitet.', 'La proposition a déjà été traitée.'],
            'FXP.ERR.override_reason_required' => ['Il motivo dello sblocco è obbligatorio.', 'The reason for the unlock is required.', 'Die Begründung für die Freigabe ist erforderlich.', 'Le motif du déblocage est obligatoire.'],
            'FXP.ERR.margin_below_minimum' => ['Il margine è inferiore al minimo richiesto: serve lo sblocco di un responsabile.', 'The margin is below the required minimum: a manager must unlock it.', 'Die Marge liegt unter dem geforderten Minimum: Eine Freigabe durch die Leitung ist erforderlich.', 'La marge est inférieure au minimum requis : le déblocage d’un responsable est nécessaire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function roundingProfiles(): array
    {
        return [
            'FXP.ROUNDING.CHF_5_RAPPEN' => ['Arrotondamento 5 Rappen CHF', 'Swiss 5 Rappen rounding CHF', '5-Rappen-Rundung CHF', 'Arrondi 5 centimes CHF'],
            'FXP.ROUNDING.RETAIL_90' => ['Retail Psicologico .90', 'Retail psychological .90', 'Retail psychologisch .90', 'Retail psychologique .90'],
            'FXP.ROUNDING.RETAIL_95' => ['Retail Psicologico .95', 'Retail psychological .95', 'Retail psychologisch .95', 'Retail psychologique .95'],
            'FXP.ROUNDING.INDUSTRIAL_4' => ['Industriale 4 Decimali', 'Industrial 4 decimals', 'Industriell 4 Dezimalstellen', 'Industriel 4 décimales'],
            'FXP.ROUNDING.EU_CENT' => ['Centesimo EUR/USD/GBP', 'Cent EUR/USD/GBP', 'Cent EUR/USD/GBP', 'Centime EUR/USD/GBP'],
            'FXP.ROUNDING.TIERED_RETAIL' => ['Retail a fasce di prezzo', 'Tiered retail', 'Retail nach Preisstufen', 'Retail par paliers de prix'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function clause(): array
    {
        return [
            'PDF.QUOTE.FX_CLAUSE.TITLE' => ['Clausola di adeguamento cambio', 'Exchange rate adjustment clause', 'Wechselkursanpassungsklausel', 'Clause d’adaptation du taux de change'],
            'PDF.QUOTE.FX_CLAUSE.STANDARD' => [
                'I prezzi sono espressi in :target e calcolati al tasso di cambio di riferimento :rate_line (fonte: :source). Qualora il tasso di cambio spot si discosti di oltre ±:threshold% dal tasso di riferimento tra la data della presente offerta e la consegna o la fatturazione, il venditore si riserva il diritto di adeguare i prezzi in misura proporzionale alla variazione del cambio, dandone comunicazione scritta al cliente.',
                'Prices are quoted in :target and calculated at the reference exchange rate :rate_line (source: :source). Should the spot exchange rate deviate by more than ±:threshold% from the reference rate between the date of this quote and delivery or invoicing, the seller reserves the right to adjust the prices in proportion to the change in the exchange rate, upon written notice to the customer.',
                'Die Preise verstehen sich in :target und sind zum Referenzwechselkurs :rate_line (Quelle: :source) berechnet. Weicht der Devisenkassakurs zwischen dem Datum dieser Offerte und der Lieferung bzw. Fakturierung um mehr als ±:threshold% vom Referenzkurs ab, behält sich der Verkäufer das Recht vor, die Preise im Verhältnis zur Kursveränderung anzupassen, unter schriftlicher Mitteilung an den Kunden.',
                'Les prix sont exprimés en :target et calculés au taux de change de référence :rate_line (source : :source). Si le taux de change au comptant s’écarte de plus de ±:threshold % du taux de référence entre la date de la présente offre et la livraison ou la facturation, le vendeur se réserve le droit d’adapter les prix proportionnellement à la variation du change, moyennant communication écrite au client.',
            ],
            'PDF.QUOTE.FX_CLAUSE.STRICT' => [
                'I prezzi sono espressi in :target e basati sul tasso di cambio di riferimento :rate_line (fonte: :source). Il venditore adeguerà i prezzi alla variazione del cambio spot rispetto al tasso di riferimento non appena questa superi ±:threshold%, con effetto dalla comunicazione scritta al cliente e anche per le offerte ancora valide.',
                'Prices are quoted in :target and based on the reference exchange rate :rate_line (source: :source). The seller will adjust the prices to the change of the spot rate against the reference rate as soon as it exceeds ±:threshold%, with effect from written notice to the customer and also for quotes that are still valid.',
                'Die Preise verstehen sich in :target und basieren auf dem Referenzwechselkurs :rate_line (Quelle: :source). Der Verkäufer passt die Preise an die Veränderung des Devisenkassakurses gegenüber dem Referenzkurs an, sobald diese ±:threshold% übersteigt, mit Wirkung ab der schriftlichen Mitteilung an den Kunden und auch für noch gültige Offerten.',
                'Les prix sont exprimés en :target et fondés sur le taux de change de référence :rate_line (source : :source). Le vendeur adaptera les prix à la variation du taux au comptant par rapport au taux de référence dès qu’elle dépasse ±:threshold %, avec effet dès la communication écrite au client et aussi pour les offres encore valables.',
            ],
            'PDF.QUOTE.FX_CLAUSE.SOURCE_SNB_BNS' => ['BNS', 'SNB', 'SNB', 'BNS'],
            'PDF.QUOTE.FX_CLAUSE.SOURCE_ECB_BCE' => ['BCE', 'ECB', 'EZB', 'BCE'],
            'PDF.QUOTE.FX_CLAUSE.SOURCE_ESTV_AFC' => ['AFC (media mensile)', 'ESTV (monthly average)', 'ESTV (Monatsmittelkurs)', 'AFC (moyenne mensuelle)'],
            'PDF.QUOTE.FX_CLAUSE.SOURCE_MANUAL' => ['tasso concordato', 'agreed rate', 'vereinbarter Kurs', 'taux convenu'],
        ];
    }
}
